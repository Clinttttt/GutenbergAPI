using GutenbergAPI.Domain.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GutenbergAPI.Domain.Entities
{
   public class StoredBook
    {

        public int Id { get; set; }
        public int BookId { get; set; }
        public string? Title { get; set; }
        public List<string>? Authors { get; set; }
        public List<string>? Languages { get; set; }
        [MaxLength]
        public string? Content { get; set; }
    }
}
