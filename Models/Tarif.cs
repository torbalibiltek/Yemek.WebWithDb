using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Yemek.Web.Models
{
    public class Tarif
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Boş Geçilemez")]
        [Display(Name = "Yemek Adı")]
        [StringLength(50)]
        public string Ad { get; set; }
        [Required(ErrorMessage = "Boş Geçilemez")]
        [Display(Name = "Malzeme")]
        public string Malzeme { get; set; }
        [Required(ErrorMessage = "Boş Geçilemez")]
        [Display(Name = "Tarifi")]
        public string Yonerge { get; set; }
       
        [Display(Name = "Yemek Fotoso")]
        public string? Foto { get; set; }


    }
}