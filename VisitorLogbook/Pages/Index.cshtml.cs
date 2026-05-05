using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VisitorLogbook.Models; // This connects to the Visitor blueprint we just made

namespace VisitorLogbook.Pages
{
    public class IndexModel : PageModel
    {
        // 1. MODEL BINDING MAGIC: 
        // [BindProperty] tells the system: "When the user clicks submit on the HTML form, 
        // automatically grab what they typed and put it inside this NewVisitor object!"
        // (We put '= new Visitor();' at the end to prevent that yellow warning line again!)
        [BindProperty]
        public Visitor NewVisitor { get; set; } = new Visitor();

        // 2. A static list to act as our "database" for this demo.
        // (Static means the list won't erase itself when the page reloads)
        public static List<Visitor> VisitorList { get; set; } = new List<Visitor>();

        // 3. This runs automatically when someone first loads the webpage
        public void OnGet()
        {
        }

        // 4. This runs automatically when someone clicks "Submit" on a form
        public IActionResult OnPost()
        {
            // ModelState.IsValid checks if they followed our rules (like filling out [Required] fields)
            if (ModelState.IsValid)
            {
                // Add the new visitor to our list
                VisitorList.Add(NewVisitor); 
                
                // Refresh the page so they can see their name added
                return RedirectToPage(); 
            }

            // If the form was blank, just stay on the page and show them an error
            return Page(); 
        }
    }
}