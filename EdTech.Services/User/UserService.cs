using Syncortex.EdTech.DTOs.Product;
using Syncortex.EdTech.DTOs.User;
using Syncortex.EdTech.Repository.Interface;
using Syncortex.EdTech.Repository.Models;
using Syncortex.EdTech.Services.User.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Category = Syncortex.EdTech.DTOs.Product.Category;
using Orders = Syncortex.EdTech.DTOs.Product.Orders;

namespace Syncortex.EdTech.Services.User
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _mailService;
        private readonly IPasswordHasherService _passwordHasher;
        public UserService(IUserRepository userRepository, IEmailService mailService, IPasswordHasherService passwordHasher)
        {
            _userRepository = userRepository;
            _mailService = mailService;
            _passwordHasher = passwordHasher;   
        }

        public bool AddUser(Syncortex.EdTech.Repository.Models.User user)
        {
            //hash password
            var hashedPassword = _passwordHasher.EncryptPassword(user.Password);
            user.Password = hashedPassword;
            bool result = _userRepository.AddUser(user);
            return result;
        }
        public UserProfile Login(Login login)
        {
           var hashedPassword = _passwordHasher.EncryptPassword(login.Password);
           login.Password = hashedPassword;
           var profile = _userRepository.Login(login);
           return profile;
        }
        public bool ForgotPassword(string EmailAddress)
        {
           UserProfile userProfile = _userRepository.ForgotPassword(EmailAddress);
           var decryptPassword = _passwordHasher.DecryptPassword(userProfile.Password);
           bool result = _mailService.sentEmail(userProfile);
           return result;
        }
        public bool AuthenticateUser()
        {
            return true;
        }

        public bool DeleteUser()
        {
            return true;
        }

        public bool UpdateUser()
        {
            return true;
        }
        public UserProfile GetUserProfile(string emailId)
        {
            return _userRepository.GetUserProfile(emailId);
        }
        public List<Category> Categories()
        {
            return _userRepository.Categories();
        }
        public bool AddMember(Syncortex.EdTech.Repository.Models.Members member)
        {
            return _userRepository.AddMember(member);
        }
        public Task<bool> AddProduct(ProductCreateDTO product)
        {
            return _userRepository.AddProduct(product);
        }
        public bool DeleteProduct(int ProductId)
        {
            return _userRepository.DeleteProduct(ProductId);
        }
        public bool DeleteMember(int memberId)
        {
            return _userRepository.DeleteMember(memberId);
        }
        public bool Order(Syncortex.EdTech.DTOs.Product.Orders order)
        {
            return _userRepository.Order(order);
        }

        public List<MembersDTO> GetAllMembers()
        {
            return _userRepository.GetAllMembers();
        }
        public List<ProductsDTO> GetAllProdutcs()
        {
            return _userRepository.GetAllProdutcs();
        }
        public List<Orders> GetAllOrders()
        {
            return _userRepository.GetAllOrders();
        }
        public bool ChangePassword(string emailID, string Password)
        {
           string encryptedPassword = _passwordHasher.EncryptPassword(Password);
            return _userRepository.ChangePassword( emailID, encryptedPassword);
        }
        public bool DeleteProductImage(int productId, string imageName)
        {
            return _userRepository.DeleteProductImage(productId, imageName);
        }
        public bool ChangeOrderStatus(int orderId, string status)
        {
            return _userRepository.ChangeOrderStatus(orderId, status);
        }
        public bool AdminAddorUpdateReviews(Rating rating)
        {
            return _userRepository.AdminAddorUpdateReviews(rating);
        }
        public bool CustomerAddReviews(Rating rating)
        {
            return _userRepository.CustomerAddReviews(rating);
        }
        public List<Rating> GetAllReviews()
        {
            return _userRepository.GetAllReviews();
        }
    }
}
