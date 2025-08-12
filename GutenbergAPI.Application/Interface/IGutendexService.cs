using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GutenbergAPI.Application.Interface
{
  public  interface IGutendexService
    {
       Task<string> DownloadBookTextAsync(string url);
    }
}
