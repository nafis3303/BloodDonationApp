using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace BloodDonationApp.EF.Tables;

public partial class Donor
{
    public int DonorId { get; set; }

    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100)]
    public string FullName { get; set; } = null!;

    [Required(ErrorMessage = "Blood group is required")]
    [StringLength(10)]
    public string BloodGroup { get; set; } = null!;

    [Required(ErrorMessage = "Contact number is required")]
    [StringLength(20)]
    public string ContactNo { get; set; } = null!;

    [Required(ErrorMessage = "City is required")]
    [StringLength(100)]
    public string City { get; set; } = null!;

    public DateOnly? LastDonationDate { get; set; }

    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
