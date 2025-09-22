using Microsoft.AspNetCore.Mvc;
using Project.Data;
using Project.Models.Docter;
using System.Collections.Generic;
using System.Linq;

namespace Project.Controllers
{
    public class DocterController : Controller
    {
        private readonly DocterDbContext _context;

        public DocterController(DocterDbContext context)
        {
            _context = context;
        }

        // GET: Displays a list of all doctors.
        public IActionResult DocterLists()
        {
            var doctors = _context.Docter.ToList();
            return View(doctors);
        }

        // GET: Displays the form to add a new doctor.
        [HttpGet]
        public IActionResult AddDetails()
        {
            ViewBag.Specializations = GetSpecializations();
            return View();
        }

        // POST: Handles form submission to add a new doctor.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddDetails(Docter docter)
        {
            if (ModelState.IsValid)
            {
                _context.Docter.Add(docter);
                _context.SaveChanges();
                return RedirectToAction("DocterLists");
            }

            ViewBag.Specializations = GetSpecializations();
            return View(docter);
        }

        // GET: Displays the form to update an existing doctor's details.
        [HttpGet]
        public IActionResult UpdateDetails(int id)
        {
            var docter = _context.Docter.FirstOrDefault(d => d.DoctorId == id);
            if (docter == null) return NotFound();

            ViewBag.Specializations = GetSpecializations();
            return View(docter);
        }

        // POST: Handles form submission to update an existing doctor's details.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateDetails(Docter docter)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Specializations = GetSpecializations();
                return View(docter);
            }

            var existing = _context.Docter.FirstOrDefault(d => d.DoctorId == docter.DoctorId);
            if (existing == null) return NotFound();

            existing.Name = docter.Name;
            existing.Specialization = docter.Specialization;
            existing.ContactNumber = docter.ContactNumber;

            _context.SaveChanges();
            return RedirectToAction("DocterLists");
        }

        // GET: Displays the form to update a doctor's availability status.
        [HttpGet]
        public IActionResult UpdateAvailability(int id)
        {
            var doctor = _context.Docter.FirstOrDefault(d => d.DoctorId == id);
            if (doctor == null) return NotFound();

            return View(doctor);
        }

        // POST: Handles form submission to update a doctor's availability status.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateAvailability(Docter docter)
        {
            var existingDoctor = _context.Docter.FirstOrDefault(d => d.DoctorId == docter.DoctorId);
            if (existingDoctor == null) return NotFound();

            existingDoctor.IsAvailable = docter.IsAvailable;
            existingDoctor.IsFree = docter.IsFree;

            _context.SaveChanges();
            return RedirectToAction("DocterLists");
        }

        // POST: Handles form submission to delete a doctor.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteDetails(int id)
        {
            var docter = _context.Docter.Find(id);
            if (docter != null)
            {
                _context.Docter.Remove(docter);
                _context.SaveChanges();
            }
            return RedirectToAction("DocterLists");
        }

        // Helper method to get a list of specializations.
        private List<string> GetSpecializations() => new List<string>
        {
            "Cardiology", "Dermatology", "Neurology", "Orthopedics",
            "Pediatrics", "Psychiatry", "Radiology", "General Medicine"
        };
    }
}