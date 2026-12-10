using System.ComponentModel.DataAnnotations;
using Nekta_MVC.Classes;

namespace Nekta_MVC.Models
{
    // Bound/validated model for the Contact Us "Tell us a little about your
    // requirement" enquiry form. Kept separate from the generic ContactUs
    // model in Connect_forms.cs, which targets a different form shape.
    public class ContactUsEnquiryModel
    {
        [Required(ErrorMessage = "Please enter your full name")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [RegularExpression(@"^(?=.*[a-zA-Z])[a-zA-Z][a-zA-Z\s.]{0,98}$", ErrorMessage = "Only alphabets, spaces and '.' are allowed")]
        [NoHtml]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Please enter your designation")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Designation must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9][a-zA-Z0-9\s.&'/()-]{0,98}$", ErrorMessage = "Designation contains invalid characters")]
        [NoHtml]
        public string? Designation { get; set; }

        [Required(ErrorMessage = "Please enter your organisation name")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Organisation name must be between 2 and 200 characters")]
        [RegularExpression(@"^[a-zA-Z0-9][a-zA-Z0-9\s.&,'()/+-]{0,198}$", ErrorMessage = "Organisation name contains invalid characters")]
        [NoHtml]
        public string? Organisation { get; set; }

        [Required(ErrorMessage = "Please enter your work email")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]{2,}@(?:[a-zA-Z0-9-]{2,}\.)+[a-zA-Z]{2,}$", ErrorMessage = "Enter a valid email address (e.g. name@company.com)")]
        [StringLength(150, MinimumLength = 6, ErrorMessage = "Email must be between 6 and 150 characters")]
        [NoHtml]
        public string? Email { get; set; }

        [RegularExpression(@"^\+?[1-9][\d\s-]{7,14}$", ErrorMessage = "Enter a valid contact number")]
        [StringLength(20, ErrorMessage = "Contact number cannot exceed 20 characters")]
        [NoHtml]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Please select your city")]
        [RegularExpression(@"^[1-9]\d*$", ErrorMessage = "Invalid city selection")]
        public string? City { get; set; }

        [StringLength(100, ErrorMessage = "City name cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9][a-zA-Z0-9\s.&,'()-]{0,98}$", ErrorMessage = "City name contains invalid characters")]
        [NoHtml]
        public string? CityName { get; set; }

        [Required(ErrorMessage = "Please select an area of interest")]
        [RegularExpression(@"^[1-9]\d*$", ErrorMessage = "Invalid area of interest selection")]
        public string? Interest { get; set; }

        [StringLength(100, ErrorMessage = "Interest name cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9][a-zA-Z0-9\s.&,'()-]{0,98}$", ErrorMessage = "Interest name contains invalid characters")]
        [NoHtml]
        public string? InterestName { get; set; }

        [StringLength(1000, ErrorMessage = "Message cannot exceed 1000 characters")]
        [RegularExpression(@"^[^<>`]*$", ErrorMessage = "Message cannot contains invalid characters")]
        [NoHtml]
        public string? Message { get; set; }

        public string? IPAddress { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Please accept the consent.")]
        public bool Consent { get; set; }
    }


    public class SalesEnquiryModel
    {
        [Required(ErrorMessage = "Please enter your full name")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [RegularExpression(@"^(?=.*[a-zA-Z])[a-zA-Z][a-zA-Z\s.]{0,98}$", ErrorMessage = "Only alphabets, spaces and '.' are allowed")]
        [NoHtml]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Please enter your organisation name")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Organisation name must be between 2 and 200 characters")]
        [RegularExpression(@"^[a-zA-Z0-9][a-zA-Z0-9\s.&,'()/+-]{0,198}$", ErrorMessage = "Organisation name contains invalid characters")]
        [NoHtml]
        public string? Organisation { get; set; }

        [Required(ErrorMessage = "Please enter your work email")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]{2,}@(?:[a-zA-Z0-9-]{2,}\.)+[a-zA-Z]{2,}$", ErrorMessage = "Enter a valid email address (e.g. name@company.com)")]
        [StringLength(150, MinimumLength = 6, ErrorMessage = "Email must be between 6 and 150 characters")]
        [NoHtml]
        public string? Email { get; set; }

        [RegularExpression(@"^\+?[1-9][\d\s-]{7,14}$", ErrorMessage = "Enter a valid contact number")]
        [StringLength(20, ErrorMessage = "Contact number cannot exceed 20 characters")]
        [NoHtml]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Please select an area of interest")]
        [RegularExpression(@"^[1-9]\d*$", ErrorMessage = "Invalid area of interest selection")]
        public string? Interest { get; set; }

        [StringLength(1000, ErrorMessage = "Message cannot exceed 1000 characters")]
        [RegularExpression(@"^[^<>`]*$", ErrorMessage = "Message cannot contain HTML or markup characters")]
        [NoHtml]
        public string? Message { get; set; }

        public string? IPAddress { get; set; }
    }

}
