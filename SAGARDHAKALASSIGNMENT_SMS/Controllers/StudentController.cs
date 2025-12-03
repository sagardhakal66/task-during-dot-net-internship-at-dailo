using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SAGARDHAKALASSIGNMENT_SMS.Models;
using SAGARDHAKALASSIGNMENT_SMS.Models.ViewModels;
using SAGARDHAKALASSIGNMENT_SMS.Repositories;
using System.IO;

namespace SAGARDHAKALASSIGNMENT_SMS.Controllers
{
    public class StudentController : Controller
    {
        private readonly IRepository<Student> _studentRepository;
        private readonly IRepository<Course> _courseRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public StudentController(
            IRepository<Student> studentRepository,
            IRepository<Course> courseRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        [Authorize(Roles = "Admin,Student")]
        public async Task<IActionResult> Index()
        {
            var students = await _studentRepository.GetAllAsync();
            return View(students);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var courses = await _courseRepository.GetAllAsync();
            var viewModel = new StudentCreateViewModel
            {
                CourseList = courses.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(StudentCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                string? imagePath = null;
                if (viewModel.ImageFile != null && viewModel.ImageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/students");
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + viewModel.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.ImageFile.CopyToAsync(fileStream);
                    }
                    imagePath = "/images/students/" + uniqueFileName;
                }

                var student = new Student
                {
                    Name = viewModel.Name,
                    Gender = viewModel.Gender,
                    Address = viewModel.Address,
                    PhoneNumber = viewModel.PhoneNumber,
                    Email = viewModel.Email,
                    Class = viewModel.Class,
                    Section = viewModel.Section,
                    ImagePath = imagePath,
                    CourseId = viewModel.CourseId
                };

                await _studentRepository.AddAsync(student);
                return RedirectToAction(nameof(Index));
            }

            // 
            var courses = await _courseRepository.GetAllAsync();
            viewModel.CourseList = courses.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            });
            return View(viewModel);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            var courses = await _courseRepository.GetAllAsync();
            var viewModel = new StudentEditViewModel
            {
                Id = student.Id,
                Name = student.Name,
                Gender = student.Gender,
                Address = student.Address,
                PhoneNumber = student.PhoneNumber,
                Email = student.Email,
                Class = student.Class,
                Section = student.Section,
                ExistingImagePath = student.ImagePath,
                CourseId = student.CourseId,
                CourseList = courses.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, StudentEditViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var student = await _studentRepository.GetByIdAsync(id);
                if (student == null)
                {
                    return NotFound();
                }

                student.Name = viewModel.Name;
                student.Gender = viewModel.Gender;
                student.Address = viewModel.Address;
                student.PhoneNumber = viewModel.PhoneNumber;
                student.Email = viewModel.Email;
                student.Class = viewModel.Class;
                student.Section = viewModel.Section;
                student.CourseId = viewModel.CourseId;

                if (viewModel.ImageFile != null && viewModel.ImageFile.Length > 0)
                {
                    // Delete the existing image if it exists
                    if (!string.IsNullOrEmpty(viewModel.ExistingImagePath))
                    {
                        string existingFilePath = Path.Combine(_webHostEnvironment.WebRootPath, viewModel.ExistingImagePath.TrimStart('/'));
                        if (System.IO.File.Exists(existingFilePath))
                        {
                            System.IO.File.Delete(existingFilePath);
                        }
                    }

                    // Upload the new image
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/students");
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + viewModel.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.ImageFile.CopyToAsync(fileStream);
                    }
                    student.ImagePath = "/images/students/" + uniqueFileName;
                }

                await _studentRepository.UpdateAsync(student);
                return RedirectToAction(nameof(Index));
            }

            // If we got this far, something failed, redisplay form
            var courses = await _courseRepository.GetAllAsync();
            viewModel.CourseList = courses.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            });
            return View(viewModel);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student != null)
            {
                // Delete the associated image if it exists
                if (!string.IsNullOrEmpty(student.ImagePath))
                {
                    string filePath = Path.Combine(_webHostEnvironment.WebRootPath, student.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                await _studentRepository.DeleteAsync(id);
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Student")]
        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
    }
}