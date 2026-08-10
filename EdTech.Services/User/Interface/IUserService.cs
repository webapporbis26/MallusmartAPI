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

namespace Syncortex.EdTech.Services.User.Interface
{
    public interface IUserService
    {
        bool AddUser(Syncortex.EdTech.Repository.Models.User user);
        bool UpdateUser();
        bool DeleteUser();
        bool AuthenticateUser();
        UserProfile Login(Login login);
        bool ForgotPassword(string EmailAddress);
        UserProfile GetUserProfile(string emailId);
        List<Category> Categories();
        bool AddMember(Syncortex.EdTech.Repository.Models.Members member);
        Task<bool> AddProduct(ProductCreateDTO product);
        bool DeleteProduct(int productId);
        bool DeleteMember(int memberId);
        bool Order(Syncortex.EdTech.DTOs.Product.Orders order);
        List<MembersDTO> GetAllMembers();
        List<ProductsDTO> GetAllProdutcs();
        List<Orders> GetAllOrders();
        bool ChangePassword(string emailID, string Password);
        bool DeleteProductImage(int productId,string imageName);
        bool ChangeOrderStatus(int orderId, string status);
        bool AdminAddorUpdateReviews(Rating rating);
        bool CustomerAddReviews(Rating rating);
        List<Rating> GetAllReviews();
    }
}
