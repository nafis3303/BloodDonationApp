using BloodDonationApp.EF;
using BloodDonationApp.EF.Tables;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationApp.Controllers
{
    public class DonorController : Controller
    {
        BloodBankDbContext db;

        public DonorController(BloodBankDbContext db)
        {
            this.db = db;
        }
        public IActionResult Details(int id)
        {
            var data = db.Donors.Find(id);
            return View(data);
        }
        public IActionResult Index()
        {
            var data = db.Donors.ToList();
            return View(data);
        }

        //Create new donor record in the database.

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Donor formObj)
        {
            if (!ModelState.IsValid)
            {
                return View(formObj);
            }

            db.Donors.Add(formObj);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Edit Donor

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = db.Donors.Find(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(Donor formObj)
        {
            if (!ModelState.IsValid)
            {
                return View(formObj);
            }

            var exObj = db.Donors.Find(formObj.DonorId);
            exObj.FullName = formObj.FullName;
            exObj.BloodGroup = formObj.BloodGroup;
            exObj.ContactNo = formObj.ContactNo;
            exObj.City = formObj.City;
            exObj.LastDonationDate = formObj.LastDonationDate;

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        //Delete donor record from the database.

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = db.Donors.Find(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Delete(Donor formObj)
        {
            var exObj = db.Donors.Find(formObj.DonorId);

            db.Donors.Remove(exObj);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
        //LINQ - Filter donors by selected blood group.
        public IActionResult FilterByBloodGroup(string bloodGroup)
        {
            var data = db.Donors.AsQueryable();
            if (!string.IsNullOrEmpty(bloodGroup))
            {
                data = data.Where(d => d.BloodGroup == bloodGroup);
            }
            ViewBag.BloodGroup = bloodGroup;
            return View(data.ToList());
        }

        //Filter Recent Donors
        public IActionResult RecentDonors()
        {
            var data = db.Donors.OrderByDescending(d => d.LastDonationDate).ToList();
            return View(data);
        }

        //Total donation counts for each donor
        public IActionResult DonationCounts()
        {
            var data = db.Donors.Select(d => new
            {
                Donor = d,
                TotalDonation = db.Donations.Count(x => x.DonorId == d.DonorId)
            }).ToList();

            ViewBag.Data = data;
            return View();
        }
        //Total Blood volume collected for each blood group
        public IActionResult TotalVolume()
        {
            var total = db.Donations.Sum(d => d.VolumeMl);
            ViewBag.Total=total;
            return View();
        }
    }
}