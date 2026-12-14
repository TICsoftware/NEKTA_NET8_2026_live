namespace Core_project_BusinessLogic.Entity.Manage
{
    public class ContactUsEnquiryMaster
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Designation { get; set; }
        public string? Organisation { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int CityId { get; set; }
        public string? CityName { get; set; }
        public int InterestId { get; set; }
        public string? InterestName { get; set; }
        public string? Query { get; set; }
        public bool Consent { get; set; }
        public DateTime? EnquiryDate { get; set; }
        public string? EnquiryStatus { get; set; }
        public string? IPAddress { get; set; }
    }

    public class SalesEnquiryMaster
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Organisation { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int InterestId { get; set; }
        public string? InterestName { get; set; }
        public string? Query { get; set; }
        public DateTime? EnquiryDate { get; set; }
        public string? EnquiryStatus { get; set; }
        public string? IPAddress { get; set; }
    }

    public class EnquiryCityMaster
    {
        public int CityId { get; set; }
        public string? CityName { get; set; }
    }

    public class EnquiryInterestMaster
    {
        public int InterestId { get; set; }
        public string? InterestName { get; set; }
    }
}
