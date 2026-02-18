using GymManagmentDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.ViweModels.MemberViewModel
{
    internal class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Name Is Required!")]
        [StringLength(maximumLength: 50, MinimumLength = 2, ErrorMessage = "Name Must Be Between 2 and 50 Chars!")]
        [RegularExpression(@"[a-zA-Z\s]*$", ErrorMessage = "Name Can Contain Only Letters And Spaces!")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email Is Required!")]
        [EmailAddress(ErrorMessage = "Invalid Email!")]
        [StringLength(maximumLength: 100, MinimumLength = 5, ErrorMessage = "Email Must Be Between 5 and 100 Chars!")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone Is Required!")]
        [Phone(ErrorMessage = "Invalid Phone Number!")]
        [RegularExpression(@"^(\+201)[0-2|5]\d{8}$", ErrorMessage = "Phone Number Must Be Valid Egyptian PhoneNumber!")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Date Of Birth Is Required!")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; } = default;

        [Required(ErrorMessage = "Gender Is Required!")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building Number Is Required!")]
        [Range(minimum: 1, maximum: 9000, ErrorMessage = "Building Number Must Be Between 1 and 9000!")]
        public int BuildingNumber { get; set; } = default;

        [Required(ErrorMessage = "Street Is Required!")]
        [StringLength(maximumLength: 30, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 and 30 Chars!")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "City Is Required!")]
        [StringLength(maximumLength: 30, MinimumLength = 2, ErrorMessage = "City Must Be Between 2 and 30 Chars!")]
        [RegularExpression(@"[a-zA-Z\s]*$", ErrorMessage = "City Can Contain Only Letters And Spaces!")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "Health Record Is Required!")]
        public HealthRecordViewModel HealthRecord { get; set; } = null!;

        [Required(ErrorMessage = "Height Is Required!")]
        [Range(minimum: 0.1, maximum: 300, ErrorMessage = "Height Must Be Greater Than 0 And Less Than 300!")]
        public decimal Height { get; set; } = default;

        [Required(ErrorMessage = "Weight Is Required!")]
        [Range(minimum: 0.1, maximum: 500, ErrorMessage = "Weight Must Be Greater Than 0 And Less Than 500!")]
        public decimal Weight { get; set; } = default;

        [Required(ErrorMessage = "Blood Type Is Required!")]
        [StringLength(maximumLength: 3, MinimumLength = 3, ErrorMessage = "Blood Type Must Be 3 Char Or Lower!")]
        public string BloodType { get; set; } = null!;
        public string? Note { get; set; }

//-------------------------------Update
public string name { get; set; } = null!; // Property Name is visible

        public string? Photo { get; set; }  // Property Photo is visible

        // Email Validation (Partially visible/standard)
        [Required(ErrorMessage = "Email Is Required!")]
        [EmailAddress(ErrorMessage = "Invalid Email Format!")] // Partially visible
        [DataType(DataType.EmailAddress)]
        [StringLength(maximumLength: 100, MinimumLength = 5, ErrorMessage = "Email Must Be Between 5 and 100 Chars!")]
        public string email { get; set; } = null!;

        // Phone Validation (Visible)
        [Required(ErrorMessage = "Phone Is Required!")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number Must Be Valid Egyptian PhoneNumber!")] // Partially visible in first set of images
        [DataType(DataType.PhoneNumber)]
        public string phone { get; set; } = null!;

        // Building Number Validation (Visible)
        [Required(ErrorMessage = "Building Number Is Required!")]
        [Range(minimum: 1, maximum: 9000, ErrorMessage = "Building Number Must Be Between 1 and 9000!")]
        public int buildingNumber { get; set; } = default;

        // Street Validation (Visible)
        [Required(ErrorMessage = "Street Is Required!")]
        [StringLength(maximumLength: 30, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 and 30 Chars!")]
        public string street { get; set; } = null!;

        // City Validation (Visible)
        [Required(ErrorMessage = "City Is Required!")]
        [StringLength(maximumLength: 30, MinimumLength = 2, ErrorMessage = "City Must Be Between 2 and 30 Chars!")]
        [RegularExpression(@"[a-zA-Z\s]*$", ErrorMessage = "City Can Contain Only Letters And Spaces!")]
        public string city { get; set; } = null!;



    }
}
