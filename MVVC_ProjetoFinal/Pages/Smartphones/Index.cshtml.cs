using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MVVC_ProjetoFinal.Data;
using MVVC_ProjetoFinal.Models;
using System.Diagnostics.Eventing.Reader;

namespace MVVC_ProjetoFinal.Pages.Smartphones
{
    public class IndexModel : PageModel
    {
        private readonly MVVC_ProjetoFinal_Smartphones_DbContext _context;

        public IndexModel(MVVC_ProjetoFinal_Smartphones_DbContext context)
        {
            _context = context;
        }


        public IList<Smartphone> Smartphones { get; set; }

        public async Task OnGetAsync()
        {
            Smartphones = await _context.Smartphones.ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var Smartphones = await _context.Smartphones.FindAsync(id);

            if (Smartphones == null)
            {
                return NotFound();
            }
            _context.Smartphones.Remove(Smartphones);
            await _context.SaveChangesAsync();
            return RedirectToPage();
        }
    }
}
