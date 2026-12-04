using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Data.Entity;
using Core;

namespace Marketplace
{
    public static class Core
    {
        public static MarketplaceDBEntities Context = new MarketplaceDBEntities();

        // Текущий авторизованный пользователь
        public static Users CurrentUser { get; set; }

        public static string[] OrderStatuses = { "Оформлен", "В обработке", "Передан в доставку", "Готов к выдаче", "Получен", "Отменён" };

        #region Хэширование
        public static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
        #endregion

        #region Аутентификация
        public static Users Register(string login, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(login)) throw new Exception("Введите логин");
            if (password.Length < 4) throw new Exception("Пароль слишком короткий");
            if (password != confirmPassword) throw new Exception("Пароли не совпадают");
            if (Context.Users.Any(u => u.Login == login)) throw new Exception("Логин уже занят");

            var userRole = Context.Roles.First(r => r.RoleName == "User");
            var user = new Users
            {
                Login = login,
                PasswordHash = HashPassword(password),
                RoleId = userRole.Id
            };
            Context.Users.Add(user);
            Context.SaveChanges();

            Context.Carts.Add(new Carts { UserId = user.Id });
            Context.SaveChanges();
            return user;
        }

        public static Users Login(string login, string password)
        {
            var hash = HashPassword(password);
            var user = Context.Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == hash);
            if (user == null) throw new Exception("Неверный логин или пароль");
            return user;
        }

        public static bool IsAdmin() => CurrentUser != null && CurrentUser.Roles.RoleName == "Admin";
        public static bool IsUser() => CurrentUser != null && CurrentUser.Roles.RoleName == "User";
        #endregion

        #region Каталог
        public static List<Products> GetProducts(string search = null, int? categoryId = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var q = Context.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(p => p.Name.Contains(search));
            if (categoryId.HasValue) q = q.Where(p => p.CategoryId == categoryId.Value);
            if (minPrice.HasValue) q = q.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue) q = q.Where(p => p.Price <= maxPrice.Value);
            return q.ToList();
        }

        public static List<Categories> GetCategories() => Context.Categories.ToList();

        public static double GetProductRating(int productId)
        {
            var reviews = Context.Reviews.Where(r => r.ProductId == productId).ToList();
            return reviews.Any() ? Math.Round(reviews.Average(r => r.Score), 1) : 0;
        }

        public static List<Reviews> GetProductReviews(int productId)
            => Context.Reviews.Where(r => r.ProductId == productId).OrderByDescending(r => r.ReviewDate).ToList();
        #endregion

        #region Корзина
        public static Carts GetUserCart() => Context.Carts.First(c => c.UserId == CurrentUser.Id);

        public static void AddToCart(int productId, int qty = 1)
        {
            var cart = GetUserCart();
            var item = cart.CartItems.FirstOrDefault(i => i.ProductId == productId);
            var product = Context.Products.Find(productId);

            if (product.StockQuantity < qty) throw new Exception("Недостаточно товара на складе");

            if (item != null) item.Quantity += qty;
            else cart.CartItems.Add(new CartItems { ProductId = productId, Quantity = qty });
            Context.SaveChanges();
        }

        public static void UpdateCartItem(int cartItemId, int newQty)
        {
            var item = Context.CartItems.Find(cartItemId);
            if (newQty <= 0) { Context.CartItems.Remove(item); }
            else { item.Quantity = newQty; }
            Context.SaveChanges();
        }

        public static void RemoveCartItem(int cartItemId)
        {
            var item = Context.CartItems.Find(cartItemId);
            if (item != null) Context.CartItems.Remove(item);
            Context.SaveChanges();
        }

        public static decimal GetCartTotal()
        {
            var cart = GetUserCart();
            decimal total = 0;
            foreach (var ci in cart.CartItems)
            {
                var p = Context.Products.Find(ci.ProductId);
                total += p.Price * ci.Quantity;
            }
            return total;
        }

        public static void ClearCart()
        {
            var cart = GetUserCart();
            Context.CartItems.RemoveRange(cart.CartItems.ToList());
            Context.SaveChanges();
        }
        #endregion

        #region Оформление заказа
        public static Orders Checkout(string deliveryType, int? pickupPointId, string address)
        {
            var cart = GetUserCart();
            var items = cart.CartItems.ToList();
            if (!items.Any()) throw new Exception("Корзина пуста");

            decimal total = 0;
            var order = new Orders
            {
                UserId = CurrentUser.Id,
                OrderDate = DateTime.Now,
                DeliveryType = deliveryType,
                Status = "Оформлен"
            };

            if (deliveryType == "Pickup")
            {
                if (!pickupPointId.HasValue) throw new Exception("Выберите ПВЗ");
                order.PickupPointId = pickupPointId.Value;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(address)) throw new Exception("Укажите адрес");
                order.DeliveryAddress = address;
            }

            foreach (var ci in items)
            {
                var p = Context.Products.Find(ci.ProductId);
                if (!p.IsAvailable) throw new Exception($"Товар '{p.Name}' недоступен");
                if (p.StockQuantity < ci.Quantity) throw new Exception($"Товар '{p.Name}': на складе только {p.StockQuantity} шт.");

                order.OrderItems.Add(new OrderItems
                {
                    ProductId = p.Id,
                    Quantity = ci.Quantity,
                    PriceAtPurchase = p.Price
                });
                total += p.Price * ci.Quantity;
                p.StockQuantity -= ci.Quantity;
            }

            if (total < 600 && deliveryType == "Delivery")
                throw new Exception("При сумме менее 600 руб. доступен только самовывоз");

            order.TotalSum = total;
            Context.Orders.Add(order);
            Context.CartItems.RemoveRange(items);
            Context.SaveChanges();
            return order;
        }

        // Быстрая покупка одного товара
        public static Orders BuyNow(int productId, int qty, string deliveryType, int? pickupPointId, string address)
        {
            AddToCart(productId, qty);
            return Checkout(deliveryType, pickupPointId, address);
        }
        #endregion

        #region Заказы
        public static List<Orders> GetUserOrders(bool newFirst = true)
        {
            var q = Context.Orders.Where(o => o.UserId == CurrentUser.Id);
            return newFirst ? q.OrderByDescending(o => o.OrderDate).ToList()
                            : q.OrderBy(o => o.OrderDate).ToList();
        }

        public static List<Orders> GetAllOrders() => Context.Orders.OrderByDescending(o => o.OrderDate).ToList();

        public static void UpdateOrderStatus(int orderId, string newStatus)
        {
            var order = Context.Orders.Find(orderId);
            order.Status = newStatus;
            Context.SaveChanges();
        }
        #endregion

        #region Избранное
        public static List<Favorites> GetUserFavorites()
            => Context.Favorites.Where(f => f.UserId == CurrentUser.Id).ToList();

        public static bool IsInFavorites(int productId)
            => Context.Favorites.Any(f => f.UserId == CurrentUser.Id && f.ProductId == productId);

        public static void ToggleFavorite(int productId)
        {
            var fav = Context.Favorites.FirstOrDefault(f => f.UserId == CurrentUser.Id && f.ProductId == productId);
            if (fav != null) Context.Favorites.Remove(fav);
            else Context.Favorites.Add(new Favorites { UserId = CurrentUser.Id, ProductId = productId });
            Context.SaveChanges();
        }

        public static void MoveFavoriteToCart(int productId)
        {
            AddToCart(productId);
            var fav = Context.Favorites.FirstOrDefault(f => f.UserId == CurrentUser.Id && f.ProductId == productId);
            if (fav != null) Context.Favorites.Remove(fav);
            Context.SaveChanges();
        }
        #endregion

        #region Отзывы
        public static void AddReview(int productId, int score, string text)
        {
            if (Context.Reviews.Any(r => r.UserId == CurrentUser.Id && r.ProductId == productId))
                throw new Exception("Вы уже оставляли отзыв на этот товар");
            Context.Reviews.Add(new Reviews
            {
                UserId = CurrentUser.Id,
                ProductId = productId,
                Score = score,
                CommentText = text,
                ReviewDate = DateTime.Now
            });
            Context.SaveChanges();
        }

        public static void DeleteReview(int reviewId)
        {
            var r = Context.Reviews.Find(reviewId);
            if (r != null) Context.Reviews.Remove(r);
            Context.SaveChanges();
        }
        #endregion

        #region Админ: Товары
        public static void AddProduct(string name, decimal price, string desc, int categoryId, string imagePath, int stock, int packQty, bool available)
        {
            Context.Products.Add(new Products
            {
                Name = name,
                Price = price,
                Description = desc,
                CategoryId = categoryId,
                ImagePath = imagePath,
                StockQuantity = stock,
                PackQuantity = packQty,
                IsAvailable = available
            });
            Context.SaveChanges();
        }

        public static void UpdateProduct(int id, string name, decimal price, string desc, int categoryId, string imagePath, int stock, int packQty, bool available)
        {
            var p = Context.Products.Find(id);
            p.Name = name; p.Price = price; p.Description = desc; p.CategoryId = categoryId;
            p.ImagePath = imagePath; p.StockQuantity = stock; p.PackQuantity = packQty; p.IsAvailable = available;
            Context.SaveChanges();
        }

        public static void DeleteProduct(int id)
        {
            var p = Context.Products.Find(id);
            if (p != null) Context.Products.Remove(p);
            Context.SaveChanges();
        }
        #endregion

        #region Админ: Категории
        public static void AddCategory(string name)
        {
            Context.Categories.Add(new Categories { Name = name });
            Context.SaveChanges();
        }
        public static void UpdateCategory(int id, string name)
        {
            Context.Categories.Find(id).Name = name;
            Context.SaveChanges();
        }
        public static void DeleteCategory(int id)
        {
            var c = Context.Categories.Find(id);
            if (c != null) Context.Categories.Remove(c);
            Context.SaveChanges();
        }
        #endregion

        #region Админ: ПВЗ
        public static List<PickupPoints> GetPickupPoints() => Context.PickupPoints.ToList();
        public static void AddPickupPoint(string name, string address)
        {
            Context.PickupPoints.Add(new PickupPoints { Name = name, Address = address });
            Context.SaveChanges();
        }
        public static void UpdatePickupPoint(int id, string name, string address)
        {
            var p = Context.PickupPoints.Find(id);
            p.Name = name; p.Address = address;
            Context.SaveChanges();
        }
        public static void DeletePickupPoint(int id)
        {
            var p = Context.PickupPoints.Find(id);
            if (p != null) Context.PickupPoints.Remove(p);
            Context.SaveChanges();
        }
        #endregion
    }
}
