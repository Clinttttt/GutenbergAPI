

using GutenbergAPI.Domain.Entities;
using GutenbergAPI.Domain.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace GutenbergAPI.Infrastructure.Data
{
   public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :base(options)
        {

        }
       public DbSet<StoredBook> StoredBooks { get; set; }
    }
}
