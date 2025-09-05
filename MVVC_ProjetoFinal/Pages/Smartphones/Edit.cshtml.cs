using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MVVC_ProjetoFinal.Data;
using MVVC_ProjetoFinal.Models;

namespace MVVC_ProjetoFinal.Pages.Smartphones
{
    public class EditModel : PageModel
    {
        private readonly MVVC_ProjetoFinal_Smartphones_DbContext _context;

        public EditModel(MVVC_ProjetoFinal_Smartphones_DbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Smartphone Smartphone { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return RedirectToPage("./Index");
            }

            var Smartphone = await _context.Smartphones.FindAsync(id);
            if (Smartphone == null) {
                return NotFound();
            }
            Smartphone = Smartphone;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Attach(Smartphone).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Smartphones.Any(e => e.id == Smartphone.id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("./Index");
        }
    }
}
