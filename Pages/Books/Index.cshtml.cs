using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Dirzu_Loreta_lab2.Data;
using Dirzu_Loreta_lab2.Models;

namespace Dirzu_Loreta_lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Dirzu_Loreta_lab2.Data.Dirzu_Loreta_lab2Context _context;

        public IndexModel(Dirzu_Loreta_lab2.Data.Dirzu_Loreta_lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book.ToListAsync();
        }
    }
}
