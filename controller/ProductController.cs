using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pocker_server.model;

namespace pocker_server.controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    { 
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context=context;
        }
        [HttpGet("get")]
        public async Task <ActionResult> Get()
        {
            var data= await _context.Product.ToListAsync();
            return data.Count()>0 ? Ok(data):BadRequest("no data");
        }
       

        
    }
}