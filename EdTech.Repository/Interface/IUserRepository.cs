using Syncortex.EdTech.DTOs.Product;
using Syncortex.EdTech.DTOs.User;
using Syncortex.EdTech.Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Category = Syncortex.EdTech.DTOs.Product.Category;
using Orders = Syncortex.EdTech.DTOs.Product.Orders;

namespace Syncortex.EdTech.Repository.Interface
{
    public interface IUserRepository
    {
        bool AddUser(Syncortex.EdTech.Repository.Models.User user);
        bool UpdateUser();
        bool DeleteUser();
        bool AuthenticateUser(string emailId);
        UserProfile Login(Login login);
        UserProfile ForgotPassword(string EmailAddress);
        UserProfile GetUserProfile(string emailId);
        List<Category> Categories();
        bool AddMember(Syncortex.EdTech.Repository.Models.Members member);
        Task<bool> AddProduct(ProductCreateDTO product);
        bool DeleteProduct(int ProductId);
        bool DeleteMember(int memberId);
        bool Order(Syncortex.EdTech.DTOs.Product.Orders order);
        List<MembersDTO> GetAllMembers();
        List<ProductsDTO> GetAllProdutcs();
        List<Orders> GetAllOrders();
        bool ChangePassword(string emailID, string Password);
        bool DeleteProductImage(int productId, string imageName);
        public bool ChangeOrderStatus(int orderId, string status);
        public bool AdminAddorUpdateReviews(Rating rating);
        public bool CustomerAddReviews(Rating rating);
        public List<Rating> GetAllReviews();
    }
}
