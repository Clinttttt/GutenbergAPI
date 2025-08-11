

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using YourApp.Entities;



namespace GutenbergAPI.Infrastructure.Data
{
   public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :base(options)
        {

        }
       public DbSet<GutendexBook> GetGutendexBooks { get; set; }
    }
}
