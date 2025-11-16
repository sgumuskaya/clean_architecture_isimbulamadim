using Core.BaseEntities;
using Core.BaseInterfaces;
using Core.Enums;

namespace Core.Entities;

public class Company : BaseEntity, IAggregateRoot
{
    public string Name { get; set; }
    public string CommercialName { get; set; }
    public string Cui { get; set; }
    public string EmailContact { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string Phone { get; set; }
    public string DomainOfActivity { get; set; }
    public List<string> AreasOfInterest { get; set; }
    public string Fax { get; set; }
    public string SiteUrl { get; set; }
    public string LinkedInUrl { get; set; }
    public string Description { get; set; }
    public string Logo { get; set; }
    public string ImageFileName { get; set; }
    public bool IsContact { get; set; }
    public CompanyStateEnum State { get; set; }

    public PreferredLanguageEnum PreferredLanguage { get; set; }

    public ICollection<User> Users { get; set; }
}