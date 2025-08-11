using System.ComponentModel.DataAnnotations;

namespace TheSandooqAPI.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "يجب ادخال اسم الفئة")]
        [Display(Name = "اسم الفئة")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "تتطلب عضو ؟")]
        public bool IsRequireMember { get; set; }

        [Display(Name = "فئة دخل ؟")]
        public bool IsIncome { get; set; }
        
        public int SandooqId { get; set; }

        /// <summary>
        /// Types Of Main categories in all sandooqs:
        /// قسط - PYM
        /// وديعة - DPI
        /// سداد - PAY
        /// عائد استثماري - IVI
        /// سلفة - LON
        /// سحب وديعة - DPE
        /// سحب اصول - ALL
        /// استثمار - IVE
        /// زكاة - ZKH
        /// </summary>
        public MainCategories? MainCategoryType { get; set; }

        public virtual Sandooq Sandooq { get; set; } = null!;
    }
}

