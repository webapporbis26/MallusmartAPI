using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Syncortex.EdTech.DTOs.Product;
using Syncortex.EdTech.DTOs.User;
using Syncortex.EdTech.Repository.Interface;
using Syncortex.EdTech.Repository.Models;
using static System.Net.Mime.MediaTypeNames;
namespace UserRepo
{
    public class UserRepository : IUserRepository
    {
        private readonly SyncortexAcademyContext _syncortexAcademyContext;
        public UserRepository(SyncortexAcademyContext syncortexAcademyContext)
        {
            _syncortexAcademyContext = syncortexAcademyContext;
        }

        public bool AddUser(Syncortex.EdTech.Repository.Models.User user)
        {
            _syncortexAcademyContext.Users.Add(user);
            _syncortexAcademyContext.SaveChanges();
            return true;
        }
        public bool UpdateUser()
        {
            return true;
        }
        public bool DeleteUser()
        {
            return true;
        }
        public bool AuthenticateUser(string emailId)
        {
            var user = _syncortexAcademyContext.Users.Any(u => u.Email == emailId);
            return user;
        }
        public UserProfile Login(Login login)
        {

            var user = _syncortexAcademyContext.Users.Where(u => u.Email == login.Email && u.Password == login.Password).FirstOrDefault();
            var UserProfile = new UserProfile();
            if (user != null)
            {
                //login success
                UserProfile.Email = user.Email;
                UserProfile.DisplayName = user.DisplayName;
                return UserProfile;
            }
            return UserProfile;
        }
        public UserProfile ForgotPassword(string EmailAddress)
        {
            var password = _syncortexAcademyContext.Users.Where(u => u.Email == EmailAddress).Select(u => u.Password).FirstOrDefault();
            Syncortex.EdTech.Repository.Models.User user = _syncortexAcademyContext.Users.Where(u => u.Email == EmailAddress).FirstOrDefault();
            var userProfile = new UserProfile();
            userProfile.Password = password;
            userProfile.Email = user.Email;
            return userProfile;
        }
        public UserProfile GetUserProfile(string emailId)
        {
            var user = _syncortexAcademyContext.Users.Where(u => u.Email == emailId).FirstOrDefault();
            var userProfile = new UserProfile();
            userProfile.PhoneNumber = user.PhoneNumber;
            userProfile.Email = user.Email;
            userProfile.Address = user.Address;
            userProfile.Gender = user.Gender;
            userProfile.Zip = user.Zip;
            userProfile.Age = user.Age;
            userProfile.City = user.City;
            userProfile.State = user.State;
            userProfile.DisplayName = user.DisplayName;
            return userProfile;
        }

        public List<Syncortex.EdTech.DTOs.Product.Category> Categories()
        {
            var categories = _syncortexAcademyContext.Categories
                .Select(c => new Syncortex.EdTech.DTOs.Product.Category
                {
                    Name = c.Name,
                    Description = c.Description,
                })
                .ToList();

            return categories;
        }

        public bool AddMember(Syncortex.EdTech.Repository.Models.Members member)
        {
            if (member.id > 0)
            {
                // 🔄 UPDATE
                var existingMember = _syncortexAcademyContext.Members
                    .FirstOrDefault(x => x.id == member.id);

                if (existingMember != null)
                {
                    existingMember.Name = member.Name;
                    existingMember.BusinessName = member.BusinessName;
                    existingMember.Place = member.Place;
                    existingMember.District = member.District;
                    existingMember.Product = member.Product;
                    existingMember.ContactNumber = member.ContactNumber;
                    existingMember.LicenceNumber = member.LicenceNumber;
                    existingMember.OwnProduct = member.OwnProduct;
                    existingMember.CreatedOn = member.CreatedOn;
                    existingMember.ModifiedOn = DateTime.Now;
                    existingMember.IsActive = member.IsActive;
                    // add other fields here

                    _syncortexAcademyContext.SaveChanges();
                    return true;
                }
                else
                {
                    return false; // not found
                }
            }
            else
            {
                // ➕ INSERT
                _syncortexAcademyContext.Members.Add(member);
                _syncortexAcademyContext.SaveChanges();
                return true;
            }
        }


        public async Task<bool> AddProduct(ProductCreateDTO products)
        {
            if (products.id > 0)
            {
                //if (product.Image == null)
                //    return BadRequest("Image is required");

                // Folder path
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot", "uploads");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // 🔄 UPDATE
                var existingProduct = _syncortexAcademyContext.Products
                    .FirstOrDefault(x => x.id == products.id);
                if (products.MainProductImage != null)
                {

                    // Unique file name
                    var fileName = Path.GetFileNameWithoutExtension(products.MainProductImage.FileName).Replace(" ", "_") + Guid.NewGuid().ToString() + Path.GetExtension(products.MainProductImage.FileName);

                    var filePath = Path.Combine(folderPath, fileName);

                    // Save file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await products.MainProductImage.CopyToAsync(stream);
                    }
                    existingProduct.MainProductImageName = fileName;
                }


                var fileNames = new List<string>();
                if (products.ProductGalleryImage != null)
                {
                    foreach (var file in products.ProductGalleryImage)
                    {
                        // Unique file name
                        var fileName = Path.GetFileNameWithoutExtension(file.FileName).Replace(" ", "_") + Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                        var filePath = Path.Combine(folderPath, fileName);

                        // Save file
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                           await file.CopyToAsync(stream);
                        }
                        fileNames.Add(fileName);
                    }

                    var imageNames = string.Join(",", fileNames
                           .Where(x => !string.IsNullOrWhiteSpace(x))
                           .Select(x => x.Trim()));
                    existingProduct.ProductGalleryImageName = existingProduct.ProductGalleryImageName + "," + imageNames;
                }
               

                if (existingProduct != null)
                {
                    existingProduct.id = products.id;
                    existingProduct.MemberID = products.MemberID;
                    existingProduct.CategoryID = products.CategoryID;
                    existingProduct.ProductName = products.ProductName;
                    existingProduct.Description = products.Description;
                    existingProduct.Price = (decimal)products.Price;
                    existingProduct.Quantity = products.Quantity;
                    existingProduct.CreatedOn = products.CreatedOn;
                    existingProduct.ModifiedOn = DateTime.Now;
                    existingProduct.IsActive = true;
                    existingProduct.Unit = products.Unit;
                    // add other fields here

                    _syncortexAcademyContext.SaveChanges();
                    return true;
                }
                else
                {
                    return false; // not found
                }
            }
            else
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);
                var mainProductImageName = "";
                if (products.MainProductImage != null)
                {

                    // Unique file name
                    var fileName = Path.GetFileNameWithoutExtension(products.MainProductImage.FileName)
                   .Replace(" ", "_")  + Guid.NewGuid().ToString() + Path.GetExtension(products.MainProductImage.FileName);

                    var filePath = Path.Combine(folderPath, fileName);

                    // Save file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await products.MainProductImage.CopyToAsync(stream);
                    }
                   mainProductImageName = fileName;
                }



                var fileNames = new List<string>();
                if (products.ProductGalleryImage != null)
                {
                    foreach (var file in products.ProductGalleryImage)
                    {
                        // Unique file name
                        var fileName = Path.GetFileNameWithoutExtension(file.FileName).Replace(" ", "_") + Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                        var filePath = Path.Combine(folderPath, fileName);

                        // Save file
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                           await file.CopyToAsync(stream);
                        }
                        fileNames.Add(fileName);
                    }
                }
                var imageNames = string.Join(",", fileNames
                           .Where(x => !string.IsNullOrWhiteSpace(x))
                           .Select(x => x.Trim()));




                // Save to DB
                var product = new Products
                {
                    ProductName = products.ProductName,
                    Description = products.Description,
                    MainProductImageName = mainProductImageName,
                    ProductGalleryImageName = imageNames, //save path
                    Price = (decimal)products.Price,
                    Quantity = products.Quantity,
                    CategoryID = products.CategoryID,
                    MemberID = products.MemberID,
                    CreatedOn = DateTime.Now,
                    Unit = products.Unit,
                    IsActive = true,
                };


                // ➕ INSERT
                _syncortexAcademyContext.Products.Add(product);
                _syncortexAcademyContext.SaveChanges();
                return true;
            }
        }

        public bool DeleteProduct(int productID)
        {
            var existingProduct = _syncortexAcademyContext.Products
                   .FirstOrDefault(x => x.id == productID);
            if (existingProduct != null)
            {
                existingProduct.IsActive = false;
            }
            _syncortexAcademyContext.SaveChanges();
            return true;
        }

        public bool DeleteMember(int memberId)
        {
            var existingProduct = _syncortexAcademyContext.Members
                   .FirstOrDefault(x => x.id == memberId);
            if (existingProduct != null)
            {
                existingProduct.IsActive = false;
            }
            _syncortexAcademyContext.SaveChanges();
            return true;
        }
        public bool Order(Syncortex.EdTech.DTOs.Product.Orders order)
        {

            foreach (var item in order.Products)
            {
                var orderItem = new Syncortex.EdTech.Repository.Models.Orders
                {
                    ProdcutId = item.ProductId,
                    Quantity = item.Quantity,
                    CustomerName = order.CustomerName,
                    Address = order.Address,
                    Mobile = order.Mobile,
                    CreatedOn = order.CreatedOn,
                    Email = order.Email,
                    Status = "Pending",
                    IsActive = true
                };

                _syncortexAcademyContext.Orders.Add(orderItem);
            }
            _syncortexAcademyContext.SaveChanges();

            return true;
        }

        public List<Syncortex.EdTech.DTOs.User.MembersDTO> GetAllMembers()
        {
            var members = _syncortexAcademyContext.Members
                .Select(c => new Syncortex.EdTech.DTOs.User.MembersDTO
                {
                    Name = c.Name,
                    BusinessName = c.BusinessName,
                    Place = c.Place,
                    District = c.District,
                    Product = c.Product,
                    ContactNumber = c.ContactNumber,
                    LicenceNumber = c.LicenceNumber,
                    OwnProduct = c.OwnProduct,
                    IsActive = c.IsActive,
                    CreatedOn = c.CreatedOn,
                    id = c.id,
                    IsRegistrationOnline = c.IsRegistrationOnline
                })
                .ToList();

            return members;
        }

        public List<Syncortex.EdTech.DTOs.Product.ProductsDTO> GetAllProdutcs()
        {
            var products = (from p in _syncortexAcademyContext.Products
                            join c in _syncortexAcademyContext.Categories
                                on p.CategoryID equals c.id
                            join m in _syncortexAcademyContext.Members
                                on p.MemberID equals m.id
                            select new
                            {
                                p,
                                c,
                                m
                            })
                            .ToList(). //  bring data into memory first
                            Select(x => new Syncortex.EdTech.DTOs.Product.ProductsDTO
                            {
                                ProductName = x.p.ProductName,
                                Description = x.p.Description,
                                MainProductImage = "/uploads/"+ x.p.MainProductImageName,
                                ProductGalleryImages = !string.IsNullOrEmpty(x.p.ProductGalleryImageName)? x.p.ProductGalleryImageName.Split(',')
                            .Select(img => "/uploads/" + img.Trim())
                            .ToList()
                        : new List<string>(),
                                Price = (decimal)x.p.Price,
                                Quantity = x.p.Quantity,
                                IsActive = x.p.IsActive,
                                CreatedOn = x.p.CreatedOn,
                                CategoryID = x.p.CategoryID,
                                MemberID = x.p.MemberID,
                                id = x.p.id,
                                CategoryName = x.c.Name,
                                MemberName = x.m.Name,
                                Unit = x.p.Unit
                            }).ToList();

            return products;
        }

        public List<Syncortex.EdTech.DTOs.Product.Orders> GetAllOrders()
        {
            var products = (from p in _syncortexAcademyContext.Products
                            join c in _syncortexAcademyContext.Orders
                                on p.id equals c.ProdcutId
                        
                            select new Syncortex.EdTech.DTOs.Product.Orders
                            {
                                CustomerName = c.CustomerName,
                                Email = c.Email,
                                Address =c.Address,
                                Mobile = c.Mobile,
                                CreatedOn = c.CreatedOn,
                                Status = c.Status,
                                Products = new List<ProductDTO>
                                {
                                     new ProductDTO
                                      {
                                          ProductId = p.id,
                                          //ProductName = p.ProductName,
                                          Quantity = c.Quantity,
                                          //Price = p.Price
                                      }
                                }
                            }).ToList();


            return products;

        }

        public bool ChangePassword(string emailID, string Password)
        {
            var existingMember = _syncortexAcademyContext.Users
                   .FirstOrDefault(x => x.Email == emailID);
            if(existingMember !=null)
            {
                existingMember.Password = Password;
                _syncortexAcademyContext.SaveChanges();
            }
            return true;
        }

        public bool DeleteProductImage(int productId, string imageName)
        {
            var product = _syncortexAcademyContext.Products.FirstOrDefault(x => x.id == productId);

            if (product == null || string.IsNullOrEmpty(product.ProductGalleryImageName))
                return false;

            // Convert string → list
            var images = product.ProductGalleryImageName
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            // Remove selected image
            if (images.Contains(imageName))
            {
                images.Remove(imageName);
            }
            else
            {
                return false; // image not found
            }

            // Convert list → string (clean, no extra commas)
            product.ProductGalleryImageName = string.Join(",", images);

            // Delete file from folder
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", imageName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            _syncortexAcademyContext.SaveChanges();

            return true;
        }

        public bool ChangeOrderStatus(int orderId, string status)
        {
            var order = _syncortexAcademyContext.Orders.FirstOrDefault(x => x.id == orderId);
            if(order !=null)
            {
                order.Status = status;
                _syncortexAcademyContext.SaveChanges();
                return true;
            }

            return true;
        }

        public bool AdminAddorUpdateReviews(Rating rating)
        {
            if (rating.ID > 0)
            {
                // 🔄 UPDATE
                var existingReview = _syncortexAcademyContext.Rating
                    .FirstOrDefault(x => x.ID == rating.ID);

                if (existingReview != null)
                {
                    existingReview.Name = rating.Name;
                    existingReview.Star = rating.Star;
                    existingReview.Location = rating.Location;
                    existingReview.Comments = rating.Comments;
                    existingReview.ModifiedOn = rating.ModifiedOn;
                    existingReview.IsActive = rating.IsActive;
                    existingReview.ReviewType = rating.ReviewType;
                    // add other fields here

                    _syncortexAcademyContext.SaveChanges();
                    return true;
                }
                else
                {
                    return false; // not found
                }
            }
            else
            {
                // ➕ INSERT
                rating.ReviewType = "Platform";
                rating.CreatedOn = DateTime.Now;
                rating.IsActive = true;
                _syncortexAcademyContext.Rating.Add(rating);
                _syncortexAcademyContext.SaveChanges();
                return true;
            }
        }

        public bool CustomerAddReviews(Rating rating)
        {
            if (rating.ID == 0)
            {
                // ➕ INSERT
                rating.CreatedOn = DateTime.Now;
                rating.IsActive = false;
                rating.ReviewType = "Product";
                _syncortexAcademyContext.Rating.Add(rating);
                _syncortexAcademyContext.SaveChanges();
                return true;
            }
            return false;
        }

        public List<Rating> GetAllReviews()
        {
            var reviews = _syncortexAcademyContext.Rating
               .Select(c => new Rating
               {
                   ID = c.ID,
                   ProductID = c.ProductID,
                   Comments = c.Comments,
                   Name = c.Name,
                   Star = c.Star,
                   ReviewType = c.ReviewType,
                   Location = c.Location,
                   CreatedOn = DateTime.Now,    
                   IsActive = c.IsActive,
                   DeletedOn = DateTime.Now,
                   ModifiedOn = c.ModifiedOn
               })
               .ToList();
            return reviews;
        }

     }
}
