using MVVC_ProjetoFinal.Models;
using Microsoft.EntityFrameworkCore;

namespace MVVC_ProjetoFinal.Data
{
    public class MVVC_ProjetoFinal_Smartphones_DbContext : DbContext
    {
        public MVVC_ProjetoFinal_Smartphones_DbContext(DbContextOptions<MVVC_ProjetoFinal_Smartphones_DbContext> options) 
            : base(options)
        {
        }
        public DbSet<Smartphone> Smartphones { get; set; }
    }
}
