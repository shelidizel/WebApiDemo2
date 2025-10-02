using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiDemo2.Models
{
    public class DodoModel
    {
     
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(15)]
            public string DodoNumber { get; set; }

            [Required]
            [DataType(DataType.DateTime)]
            public DateTime PoDate { get; set; } = DateTime.Now.Date;


            [Required]
            [Column(TypeName = "smallmoney")]
            [DisplayFormat(DataFormatString = "{0:0.000}", ApplyFormatInEditMode = true)]
            [Range(1, 1000000, ErrorMessage = "Should be greater than 0")]
            public decimal ExchangeRate { get; set; }

            [Required]
            [Column(TypeName = "smallmoney")]
            public decimal DiscountPercentage { get; set; }

            [Required]
            [MaxLength(100)]
            public string QuotationNumber { get; set; }

            [Required]
            [DataType(DataType.DateTime)]
            public DateTime QuotationDate { get; set; } = DateTime.Now.Date;

            [Required]
            [MaxLength(500)]
            public string PaymentTerms { get; set; }

            [Required]
            [MaxLength(500)]
            public string Remarks { get; set; }
        }
    }



