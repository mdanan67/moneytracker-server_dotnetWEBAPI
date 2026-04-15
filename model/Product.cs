using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Antiforgery;

namespace pocker_server.model
{
    public class Product
    {
        public int Id {get;set;}
        [Required]
    
        public string name {get;set;}
        public string Price {get;set;}
        public  int Quantity {get;set;}
    }
}