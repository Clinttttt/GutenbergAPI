using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GutenbergAPI.Domain.Model
{
    public class BookResponse
    {
        public string? Title { get; set; }
        public Dictionary<string, string>? Formats { get; set; }
    }
}
