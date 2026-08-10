using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Syncortex.EdTech.DTOs.Product;
using Syncortex.EdTech.DTOs.User;
using Syncortex.EdTech.Repository.Models;
using Syncortex.EdTech.Services.User.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Category = Syncortex.EdTech.DTOs.Product.Category;
using Orders = Syncortex.EdTech.DTOs.Product.Orders;

namespace Syncortex.EdTech.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IUserService _userService;
        private IConfiguration _config;
        public ProductController(IUserService userService, IConfiguration config)
        {
            _userService = userService;
            _config = config;
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("GetAllCategories")]

        public List<Category> Categories()
        {

            var userProfile = _userService.Categories();
            return userProfile;
        }

        [Consumes("multipart/form-data")]
        [AllowAnonymous]
        [HttpPost]
        [Route("AddOrUpdateProduct")]
        
        public Task<bool> AddProduct([FromForm] Syncortex.EdTech.DTOs.Product.ProductCreateDTO product)
        {
            var result = _userService.AddProduct(product);
            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteProduct")]

        public bool DeleteProduct(int ProductId)
        {
            var result = _userService.DeleteProduct(ProductId);
            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("SaveOrderDetails")]

        public bool Orders([FromBody] Syncortex.EdTech.DTOs.Product.Orders order)
        {
            var result = _userService.Order(order);
            return result;
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("GetAllProdutcs")]

        public List<ProductsDTO> Produtcs()
        {

            var products = _userService.GetAllProdutcs();
            return products;
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("GetAllOrders")]

        public List<Orders> GetAllOrders()
        {
            var products = _userService.GetAllOrders();
            return products;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("DeleteProductImage")]
        public bool DeleteProductImage(int productId, string imageName)
        {
            var isDeleted = _userService.DeleteProductImage(productId, imageName);
            return isDeleted;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("ChangeOrderStatus")]
        public bool ChangeOrderStatus(int orderId, string status)
        {
            var isDeleted = _userService.ChangeOrderStatus(orderId, status);
            return isDeleted;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("AdminAddorUpdateReviews")]
        public bool AdminAddorUpdateReviews([FromForm] Syncortex.EdTech.Repository.Models.Rating rating)
        {
            return _userService.AdminAddorUpdateReviews(rating);
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("CustomerAddReviews")]
        public bool CustomerAddReviews([FromForm] Syncortex.EdTech.Repository.Models.Rating rating)
        {
            return _userService.CustomerAddReviews(rating);
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("GetAllReviews")]
        public List<Rating> GetAllReviews()
        {
            return _userService.GetAllReviews();
        }
    }
}
