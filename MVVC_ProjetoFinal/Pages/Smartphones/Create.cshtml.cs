using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MVVC_ProjetoFinal.Data;
using MVVC_ProjetoFinal.Models;

namespace MVVC_ProjetoFinal.Pages.Smartphones
{
    public class CreateModel : PageModel
    {
        private readonly MVVC_ProjetoFinal_Smartphones_DbContext _context;

        public CreateModel(MVVC_ProjetoFinal_Smartphones_DbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Smartphone Smartphone { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Smartphones.Add(Smartphone);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
