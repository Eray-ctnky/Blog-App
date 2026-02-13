using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MyBlogV2.Models
{
    public class BlogContext : DbContext
    {
         public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public BlogContext(DbContextOptions<BlogContext> options) : base(options)
        {
        }
    }    
}


