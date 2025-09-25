// Updated User.cs in SMSystem.Core
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Core
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        [StringLength(100, ErrorMessage = "الاسم الكامل لا يمكن أن يتجاوز 100 حرف")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "اسم المستخدم مطلوب")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "اسم المستخدم يجب أن يكون بين 3 و 50 حرف")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "كلمة السر مطلوبة")]
        public string Password { get; set; }

        [Required(ErrorMessage = "الصـلاحية مطلوبة")]
        public string Role { get; set; }
    }
}