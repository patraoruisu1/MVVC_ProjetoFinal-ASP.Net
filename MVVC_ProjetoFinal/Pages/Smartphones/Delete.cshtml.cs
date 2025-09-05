using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MVVC_ProjetoFinal.Data;
using MVVC_ProjetoFinal.Models;

namespace MVVC_ProjetoFinal.Pages.Smartphones
{
    public class DeleteModel : PageModel
    {
        private readonly MVVC_ProjetoFinal_Smartphones_DbContext _context;

        public DeleteModel(MVVC_ProjetoFinal_Smartphones_DbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Smartphone Smartphone { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Smartphone = await _context.Smartphones.FindAsync(id);

            if (Smartphone == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Smartphone = await _context.Smartphones.FindAsync(id);

            if (Smartphone != null)
            {
                _context.Smartphones.Remove(Smartphone);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }

    }
}
