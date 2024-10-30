using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;
using System;

namespace AppForClothes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ApplicationDBContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        

    }
}
