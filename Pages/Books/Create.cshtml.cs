using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ciupercovici_Andrei_Lab2.Data;
using Ciupercovici_Andrei_Lab2.Models;

namespace Ciupercovici_Andrei_Lab2.Pages.Books
{
    public class CreateModel : BookCategoriesPageModel
    {
        private readonly Ciupercovici_Andrei_Lab2.Data.Ciupercovici_Andrei_Lab2Context _context;

        public CreateModel(Ciupercovici_Andrei_Lab2.Data.Ciupercovici_Andrei_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            // Project Author list to include a combined FirstName + LastName for display
            var authors = _context.Author
                .Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName })
                .ToList();

            ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName");
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            var Book = new Book();
            Book.BookCategories = new List<BookCategory>();
            PopulateAssignedCategoryData(_context, Book);
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {

            var newBook = new Book();
            if (selectedCategories != null)
            {
                newBook.BookCategories = new List<BookCategory>();
                foreach (var cat in selectedCategories)
                {
                    var catToAdd = new BookCategory
                    {
                        CategoryID = int.Parse(cat)
                    };
                    newBook.BookCategories.Add(catToAdd);
                }
            }
            Book.BookCategories = newBook.BookCategories;
            _context.Book.Add(Book);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
