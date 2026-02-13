using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AdminBlog.Models{
    public class  Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}