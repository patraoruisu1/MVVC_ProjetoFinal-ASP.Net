using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVVC_ProjetoFinal.Models
{
    public class Smartphone
    {
        [Key]
        public int id { get; set; }

        [Column("Nome do Smartphone")]
        public required string Nome { get; set; }

        [Column("Marca")]
        public required string Marca { get; set; }

        [Column("Sistema de Operação")]
        public required string Sistema { get; set; }

        [Column("Cor")]
        public required string Cor { get; set; }

        [Column("Unidades do stock")]
        public int Stock { get; set; }

        [Column("Armazenamento interno")]
        public int Armazenamento { get; set; }

        [Column("Preço da Compra")]
        public decimal PreçoCompra { get; set; }

        
        [Required, Range(0.01, 20000.00)]
        [Column("Preço da Venda")]
        public decimal PreçoVenda { get; set; }
    }
}
