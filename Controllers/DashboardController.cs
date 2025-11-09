using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceSystem.Data;
using StudentAttendanceSystem.Models;
using StudentAttendanceSystem.Models.ViewModels;

namespace StudentAttendanceSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly FinalExam2025Context _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DashboardController(FinalExam2025Context context, UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: DashboardController
        public async Task<ActionResult> DashboardIndex()
        {
            ViewBag.Teachers = new List<Teacher>(); // Initialize empty list
            ViewBag.Groups = new List<Group>(); // Initialize empty list
            
            // If user is admin, load teachers and groups list
            if (User.IsInRole("admin"))
            {
                try
                {
                    var teachers = await _context.Teachers
                        .Include(t => t.User)
                        .Where(t => t.User.IsActive)
                        .ToListAsync();
                    ViewBag.Teachers = teachers.ToList();

                    var groups = await _context.Groups
                        .Include(g => g.Teacher)
                        .ThenInclude(t => t!.User)
                        .Where(g => g.IsActive)
                        .ToListAsync();
                    ViewBag.Groups = groups.ToList();
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Error loading data: {ex.Message}";
                    ViewBag.Teachers = new List<Teacher>();
                    ViewBag.Groups = new List<Group>();
                }
            }
            
            return View();
        }

        // POST: Seed Sample Data (Admin only)
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> SeedSampleData()
        {
            try
            {
                // Define the sample groups
                var sampleGroups = new[]
                {
                    new { Name = "FT SD M 16", Description = "Full Time Software Development Morning 2016" },
                    new { Name = "FT SD M 17", Description = "Full Time Software Development Morning 2017" },
                    new { Name = "FT SD M 18", Description = "Full Time Software Development Morning 2018" },
                    new { Name = "PT SD E 16", Description = "Part Time Software Development Evening 2016" }
                };

                // Define the sample students for FT SD M 16
                var sampleStudents = new[]
                {
                    new { Id = 1, Name = "Chhiv Serhout", Email = "chhiv.serhout@example.com" },
                    new { Id = 2, Name = "Chhon Sophea", Email = "chhon.sophea@example.com" },
                    new { Id = 3, Name = "Long Tithvisal", Email = "long.tithvisal@example.com" },
                    new { Id = 4, Name = "Maky Ratharo", Email = "maky.ratharo@example.com" },
                    new { Id = 5, Name = "Oum Sokchanmony", Email = "oum.sokchanmony@example.com" },
                    new { Id = 6, Name = "Pan Seavmey", Email = "pan.seavmey@example.com" },
                    new { Id = 7, Name = "Phon Seyhaksetha", Email = "phon.seyhaksetha@example.com" },
                    new { Id = 8, Name = "Ren Ly Longheng", Email = "ren.longheng@example.com" },
                    new { Id = 9, Name = "Sann Sothearith", Email = "sann.sothearith@example.com" },
                    new { Id = 10, Name = "Than Reaksmey", Email = "than.reaksmey@example.com" },
                    new { Id = 11, Name = "Thay Vichet", Email = "thay.vichet@example.com" },
                    new { Id = 12, Name = "Top Leangmenglong", Email = "top.leangmenglong@example.com" }
                };

                // Create groups if they don't exist
                Group? ftSdM16Group = null;
                foreach (var sampleGroup in sampleGroups)
                {
                    var existingGroup = await _context.Groups
                        .FirstOrDefaultAsync(g => g.Name == sampleGroup.Name);
                    
                    if (existingGroup == null)
                    {
                        var newGroup = new Group
                        {
                            Name = sampleGroup.Name,
                            Description = sampleGroup.Description,
                            CreatedAt = DateTime.Now,
                            IsActive = true
                        };
                        
                        _context.Groups.Add(newGroup);
                        await _context.SaveChangesAsync();
                        
                        if (sampleGroup.Name == "FT SD M 16")
                        {
                            ftSdM16Group = newGroup;
                        }
                        
                        Console.WriteLine($"Created group: {sampleGroup.Name}");
                    }
                    else
                    {
                        if (sampleGroup.Name == "FT SD M 16")
                        {
                            ftSdM16Group = existingGroup;
                        }
                        Console.WriteLine($"Group already exists: {sampleGroup.Name}");
                    }
                }

                // Create students for FT SD M 16 group if they don't exist
                if (ftSdM16Group != null)
                {
                    foreach (var sampleStudent in sampleStudents)
                    {
                        var existingUser = await _userManager.FindByEmailAsync(sampleStudent.Email);
                        if (existingUser == null)
                        {
                            var nameParts = sampleStudent.Name.Split(' ', 2);
                            var firstName = nameParts[0];
                            var lastName = nameParts.Length > 1 ? nameParts[1] : "";

                            // Create ApplicationUser
                            var user = new ApplicationUser
                            {
                                UserName = sampleStudent.Email,
                                Email = sampleStudent.Email,
                                FirstName = firstName,
                                LastName = lastName,
                                EmailConfirmed = true,
                                IsActive = true
                            };

                            var result = await _userManager.CreateAsync(user, "Student123!"); // Default password
                            if (result.Succeeded)
                            {
                                // Assign student role
                                await _userManager.AddToRoleAsync(user, "student");

                                // Create Student record
                                var student = new Student
                                {
                                    UserId = user.Id,
                                    StudentNumber = $"STU{sampleStudent.Id:D3}",
                                    GroupId = ftSdM16Group.Id,
                                    EnrollmentDate = DateTime.Now
                                };

                                _context.Students.Add(student);
                                await _context.SaveChangesAsync();
                                
                                Console.WriteLine($"Created student: {sampleStudent.Name}");
                            }
                            else
                            {
                                Console.WriteLine($"Failed to create user for {sampleStudent.Name}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"User already exists: {sampleStudent.Email}");
                        }
                    }
                }

                // Create sample subjects if they don't exist
                var sampleSubjects = new[]
                {
                    new { Name = "Programming Fundamentals", Code = "PROG101", Description = "Introduction to programming concepts and problem-solving" },
                    new { Name = "Database Systems", Code = "DB201", Description = "Database design, SQL, and database management" },
                    new { Name = "Web Development", Code = "WEB301", Description = "HTML, CSS, JavaScript, and web technologies" },
                    new { Name = "Software Engineering", Code = "SE401", Description = "Software development lifecycle and methodologies" },
                    new { Name = "Data Structures", Code = "DS201", Description = "Arrays, linked lists, stacks, queues, and algorithms" },
                    new { Name = "Object-Oriented Programming", Code = "OOP301", Description = "OOP principles and design patterns" },
                    new { Name = "Mobile App Development", Code = "MOB401", Description = "iOS and Android application development" },
                    new { Name = "Network Security", Code = "SEC501", Description = "Cybersecurity fundamentals and network protection" }
                };

                foreach (var sampleSubject in sampleSubjects)
                {
                    var existingSubject = await _context.Subjects
                        .FirstOrDefaultAsync(s => s.Name == sampleSubject.Name || s.Code == sampleSubject.Code);
                    
                    if (existingSubject == null)
                    {
                        var newSubject = new Subject
                        {
                            Name = sampleSubject.Name,
                            Code = sampleSubject.Code,
                            Description = sampleSubject.Description,
                            CreatedAt = DateTime.Now,
                            IsActive = true
                        };
                        
                        _context.Subjects.Add(newSubject);
                        Console.WriteLine($"Created subject: {sampleSubject.Name}");
                    }
                    else
                    {
                        Console.WriteLine($"Subject already exists: {sampleSubject.Name}");
                    }
                }

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Sample data seeded successfully!" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding data: {ex.Message}");
                return BadRequest(new { success = false, message = $"Error seeding data: {ex.Message}" });
            }
        }

        // POST: Add Teacher (Admin only)
        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTeacher(AddTeacherViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required fields correctly.";
                return RedirectToAction("DashboardIndex");
            }

            try
            {
                // Create ApplicationUser
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmailConfirmed = true // Auto-confirm email for teachers
                };

                // Handle avatar upload if provided
                if (model.AvatarFile != null && model.AvatarFile.Length > 0)
                {
                    // Validate file - support multiple image formats
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp", ".svg" };
                    var fileExtension = Path.GetExtension(model.AvatarFile.FileName).ToLowerInvariant();
                    
                    if (Array.IndexOf(allowedExtensions, fileExtension) >= 0 && model.AvatarFile.Length <= 2 * 1024 * 1024) // 2MB limit
                    {
                        // Create uploads directory if it doesn't exist
                        var uploadsDir = Path.Combine(_webHostEnvironment.WebRootPath, "images", "profiles");
                        if (!Directory.Exists(uploadsDir))
                        {
                            Directory.CreateDirectory(uploadsDir);
                        }

                        // Generate unique filename
                        var fileName = $"teacher_{Guid.NewGuid()}{fileExtension}";
                        var filePath = Path.Combine(uploadsDir, fileName);

                        // Save file
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await model.AvatarFile.CopyToAsync(stream);
                        }

                        user.Avatar = $"/images/profiles/{fileName}";
                    }
                }

                // Create user account
                var result = await _userManager.CreateAsync(user, model.Password);
                
                if (result.Succeeded)
                {
                    // Add to Teacher role
                    await _userManager.AddToRoleAsync(user, "teacher");

                    // Create Teacher record
                    var teacher = new Teacher
                    {
                        UserId = user.Id,
                        Specialization = model.Specialization ?? string.Empty,
                        Bio = model.Bio ?? string.Empty,
                        HireDate = DateTime.Now,
                        User = user
                    };

                    try
                    {
                        _context.Teachers.Add(teacher);
                        await _context.SaveChangesAsync();

                        TempData["SuccessMessage"] = $"Teacher {model.FirstName} {model.LastName} has been created successfully! Login credentials: {model.Email}";
                    }
                    catch (Exception dbEx)
                    {
                        // If database save fails, try to remove the user account
                        await _userManager.DeleteAsync(user);
                        TempData["ErrorMessage"] = $"Failed to save teacher to database: {dbEx.Message}";
                    }
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    TempData["ErrorMessage"] = $"Failed to create teacher account: {errors}";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while creating the teacher: {ex.Message}";
            }

            return RedirectToAction("DashboardIndex");
        }

        // POST: Add Group (Admin only)
        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddGroup(AddGroupViewModel model)
        {
            // Log received data for debugging
            Console.WriteLine($"AddGroup called with: Name='{model?.Name ?? "NULL"}', GroupName='{model?.GroupName ?? "NULL"}', Description='{model?.Description ?? "NULL"}', TeacherId='{model?.TeacherId}'");
            
            // Log form data received
            Console.WriteLine("Form data received:");
            foreach (var key in Request.Form.Keys)
            {
                Console.WriteLine($"  {key}: {Request.Form[key]}");
            }
            
            // Handle both Name and GroupName fields - do this BEFORE validation
            var groupName = !string.IsNullOrEmpty(model?.Name) ? model.Name : model?.GroupName;
            if (string.IsNullOrEmpty(groupName))
            {
                Console.WriteLine("Both Name and GroupName are empty");
                return BadRequest(new { success = false, message = "Group name is required." });
            }
            
            // Update the model Name field to use the correct value
            if (model != null)
            {
                if (string.IsNullOrEmpty(model.Name) && !string.IsNullOrEmpty(model.GroupName))
                {
                    model.Name = model.GroupName;
                    Console.WriteLine($"Using GroupName '{model.GroupName}' as Name");
                }
                
                // Clear ModelState for Name field and re-validate with the updated value
                ModelState.Remove("Name");
                if (!string.IsNullOrEmpty(model.Name))
                {
                    // Manually validate the Name field
                    if (model.Name.Length > 100)
                    {
                        ModelState.AddModelError("Name", "Group name must be 100 characters or less.");
                    }
                }
                else
                {
                    ModelState.AddModelError("Name", "Group name is required.");
                }
            }
            
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                var errorMessage = $"Validation failed: {string.Join(", ", errors)}";
                Console.WriteLine($"AddGroup validation failed: {errorMessage}");
                return BadRequest(new { success = false, message = errorMessage });
            }

            try
            {
                var group = new Group
                {
                    Name = model?.Name ?? string.Empty,
                    Description = model?.Description ?? string.Empty,
                    TeacherId = model?.TeacherId,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                _context.Groups.Add(group);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Group '{model?.Name}' created successfully");
                return Ok(new { success = true, message = $"Group '{model?.Name}' created successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to create group: {ex.Message}");
                return BadRequest(new { success = false, message = $"Failed to create group: {ex.Message}" });
            }
        }

        // POST: Add Student (Admin only)
        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStudent(AddStudentViewModel model)
        {
            // Log received data for debugging
            Console.WriteLine($"AddStudent called with: FirstName='{model.FirstName}', LastName='{model.LastName}', Email='{model.Email}', StudentNumber='{model.StudentNumber}', GroupId='{model.GroupId}'");
            
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                var errorMessage = $"Validation failed: {string.Join(", ", errors)}";
                Console.WriteLine($"AddStudent validation failed: {errorMessage}");
                return BadRequest(new { success = false, message = errorMessage });
            }

            try
            {
                // Create ApplicationUser for student
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmailConfirmed = true
                };

                // Handle profile picture upload if provided
                string? profilePictureFileName = null;
                if (model.AvatarFile != null && model.AvatarFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp", ".svg" };
                    var fileExtension = Path.GetExtension(model.AvatarFile.FileName).ToLowerInvariant();
                    if (Array.IndexOf(allowedExtensions, fileExtension) >= 0 && model.AvatarFile.Length <= 5 * 1024 * 1024) // 5MB limit for high-quality images
                    {
                        var uploadsDir = Path.Combine(_webHostEnvironment.WebRootPath, "images", "students");
                        if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);
                        
                        // Use student's full name for the filename
                        var studentFullName = $"{model.FirstName} {model.LastName}";
                        profilePictureFileName = $"{studentFullName}{fileExtension}";
                        var filePath = Path.Combine(uploadsDir, profilePictureFileName);
                        
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await model.AvatarFile.CopyToAsync(stream);
                        }
                        
                        Console.WriteLine($"Profile picture saved as: {profilePictureFileName}");
                    }
                }

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    // Assign student role
                    await _userManager.AddToRoleAsync(user, "student");

                    var student = new Student
                    {
                        UserId = user.Id,
                        StudentNumber = model.StudentNumber,
                        GroupId = model.GroupId,
                        ProfilePicture = profilePictureFileName, // Store the exact filename
                        EnrollmentDate = DateTime.Now
                    };

                    _context.Students.Add(student);
                    await _context.SaveChangesAsync();

                    Console.WriteLine($"Student {model.FirstName} {model.LastName} created successfully");
                    return Ok(new { success = true, message = $"Student {model.FirstName} {model.LastName} created successfully." });
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    Console.WriteLine($"Failed to create student account: {errors}");
                    return BadRequest(new { success = false, message = $"Failed to create student account: {errors}" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while creating the student: {ex.Message}");
                return BadRequest(new { success = false, message = $"An error occurred while creating the student: {ex.Message}" });
            }
        }

        // POST: Add Subject (Admin only)
        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSubject(AddSubjectViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required fields correctly.";
                return RedirectToAction("DashboardIndex");
            }

            try
            {
                var subject = new Subject
                {
                    Name = model.Name,
                    Code = model.Code,
                    Description = model.Description ?? string.Empty,
                    TeacherId = model.TeacherId,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                _context.Subjects.Add(subject);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Subject '{model.Name}' created successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to create subject: {ex.Message}";
            }

            return RedirectToAction("DashboardIndex");
        }

        // GET: Simple test endpoint to verify API is working
        [HttpGet]
        [AllowAnonymous]
        public IActionResult TestAPI()
        {
            Console.WriteLine("TestAPI called - returning test data");
            return Json(new { message = "API is working!", timestamp = DateTime.Now });
        }

        // GET: Check ProfilePicture status in database (Admin only)
        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> CheckProfilePictureStatus()
        {
            try
            {
                var allStudents = await _context.Students
                    .Include(s => s.User)
                    .Select(s => new {
                        Id = s.Id,
                        Name = $"{s.User.FirstName} {s.User.LastName}",
                        StudentNumber = s.StudentNumber,
                        ProfilePicture = s.ProfilePicture,
                        HasProfilePicture = !string.IsNullOrEmpty(s.ProfilePicture)
                    })
                    .ToListAsync();

                var withPictures = allStudents.Where(s => s.HasProfilePicture).ToList();
                var withoutPictures = allStudents.Where(s => !s.HasProfilePicture).ToList();

                return Json(new {
                    success = true,
                    totalStudents = allStudents.Count,
                    withProfilePictures = withPictures.Count,
                    withoutProfilePictures = withoutPictures.Count,
                    studentsWithPictures = withPictures,
                    studentsWithoutPictures = withoutPictures
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // POST: Update ProfilePicture for existing students (Admin only)
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateExistingStudentsProfilePictures()
        {
            try
            {
                Console.WriteLine("Starting to update ProfilePicture for existing students...");
                
                var studentsImagesPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "students");
                var supportedExtensions = new[] { ".webp", ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".svg" };
                
                if (!Directory.Exists(studentsImagesPath))
                {
                    return BadRequest(new { success = false, message = "Students images directory not found." });
                }

                // Get all students without ProfilePicture set
                var studentsToUpdate = await _context.Students
                    .Include(s => s.User)
                    .Where(s => string.IsNullOrEmpty(s.ProfilePicture))
                    .ToListAsync();

                int updatedCount = 0;

                foreach (var student in studentsToUpdate)
                {
                    var fullName = $"{student.User.FirstName} {student.User.LastName}";
                    Console.WriteLine($"Processing student: {fullName}");

                    // Check for existing image files
                    foreach (var extension in supportedExtensions)
                    {
                        var expectedFileName = $"{fullName}{extension}";
                        var filePath = Path.Combine(studentsImagesPath, expectedFileName);
                        
                        if (System.IO.File.Exists(filePath))
                        {
                            Console.WriteLine($"Found image for {fullName}: {expectedFileName}");
                            student.ProfilePicture = expectedFileName;
                            updatedCount++;
                            break; // Use the first match
                        }
                    }
                }

                if (updatedCount > 0)
                {
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Updated ProfilePicture for {updatedCount} students");
                }

                return Ok(new 
                { 
                    success = true, 
                    message = $"Updated ProfilePicture for {updatedCount} out of {studentsToUpdate.Count} students without profile pictures.",
                    updatedCount = updatedCount,
                    totalChecked = studentsToUpdate.Count
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating ProfilePicture for existing students: {ex.Message}");
                return BadRequest(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // GET: Get students by group name
        [HttpGet]
        [AllowAnonymous] // Temporarily allow anonymous access for testing
        public async Task<IActionResult> GetStudentsByGroup(string groupName)
        {
            try
            {
                Console.WriteLine($"GetStudentsByGroup called with groupName: '{groupName}'");
                
                if (string.IsNullOrEmpty(groupName))
                {
                    Console.WriteLine("Empty group name, returning empty array");
                    return Json(new List<object>());
                }
                
                // Return test data first to see if the issue is with the database query
                if (groupName == "TEST")
                {
                    Console.WriteLine("Returning test student data");
                    return Json(new[]
                    {
                        new { Id = 999, Name = "Test Student", Avatar = "/images/students/default-avatar.png", StudentNumber = "TEST001", Email = "test@example.com" }
                    });
                }

                // Find the group by name
                var group = await _context.Groups
                    .FirstOrDefaultAsync(g => g.Name == groupName && g.IsActive);

                if (group == null)
                {
                    Console.WriteLine($"Group '{groupName}' not found in database");
                    return Json(new List<object>());
                }

                Console.WriteLine($"Found group: {group.Name} (ID: {group.Id})");

                // Get students in this group with their profile pictures
                var studentsFromDb = await _context.Students
                    .Include(s => s.User)
                    .Where(s => s.GroupId == group.Id && s.User.IsActive)
                    .Select(s => new {
                        s.Id,
                        s.StudentNumber,
                        s.ProfilePicture,
                        FirstName = s.User.FirstName,
                        LastName = s.User.LastName,
                        Email = s.User.Email
                    })
                    .ToListAsync();

                Console.WriteLine($"Loaded {studentsFromDb.Count} students from database for group '{groupName}'");

                var students = studentsFromDb.Select(s =>
                {
                    var fullName = $"{s.FirstName ?? ""} {s.LastName ?? ""}".Trim();
                    string avatar;
                    
                    // Use ProfilePicture field from database if available
                    if (!string.IsNullOrEmpty(s.ProfilePicture))
                    {
                        avatar = $"/images/students/{s.ProfilePicture}";
                        Console.WriteLine($"✅ Loading ProfilePicture from database: '{fullName}' -> {s.ProfilePicture}");
                    }
                    else
                    {
                        avatar = "/images/students/default-avatar.png";
                        Console.WriteLine($"⚠️ No ProfilePicture in database for '{fullName}', using default avatar");
                    }
                    
                    return new
                    {
                        Id = s.Id,
                        Name = fullName,
                        Avatar = avatar,
                        StudentNumber = s.StudentNumber,
                        Email = s.Email,
                        ProfilePictureFile = s.ProfilePicture // Include the raw filename for debugging
                    };
                }).ToList();

                Console.WriteLine($"Found {students.Count} students in group '{groupName}'");
                
                // Log the actual data being returned for debugging
                foreach (var student in students)
                {
                    Console.WriteLine($"Student: Id={student.Id}, Name='{student.Name}', Avatar='{student.Avatar}'");
                }
                
                return Json(students);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting students for group {groupName}: {ex.Message}");
                return Json(new List<object>());
            }
        }

        // GET: Group Attendance Page
        public async Task<IActionResult> GroupAttendance()
        {
            Console.WriteLine("GroupAttendance action called");
            
            try
            {
                var groups = await _context.Groups
                    .Where(g => g.IsActive)
                    .OrderBy(g => g.Name)
                    .ToListAsync();
                Console.WriteLine($"Found {groups.Count} groups");

                var subjects = await _context.Subjects
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                Console.WriteLine($"Found {subjects.Count} subjects");

                var teachers = await _context.Teachers
                    .Include(t => t.User)
                    .OrderBy(t => t.User.FirstName)
                    .ToListAsync();
                Console.WriteLine($"Found {teachers.Count} teachers");

                ViewBag.Groups = groups;
                ViewBag.Subjects = subjects;
                ViewBag.Teachers = teachers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GroupAttendance: {ex.Message}");
                TempData["ErrorMessage"] = $"Error loading attendance page: {ex.Message}";
                ViewBag.Groups = new List<Group>();
                ViewBag.Subjects = new List<Subject>();
                ViewBag.Teachers = new List<Teacher>();
            }

            Console.WriteLine("Returning GroupAttendance view");
            return View();
        }

        // API: Get Students for Attendance by Group
        [HttpGet]
        public async Task<IActionResult> GetStudentsForAttendance(int groupId)
        {
            try
            {
                Console.WriteLine($"GetStudentsForAttendance called with groupId: {groupId}");
                
                // First check if the group exists
                var group = await _context.Groups.FirstOrDefaultAsync(g => g.Id == groupId);
                if (group == null)
                {
                    Console.WriteLine($"Group with ID {groupId} not found");
                    return Json(new List<object>());
                }
                
                Console.WriteLine($"Found group: {group.Name}");

                var students = await _context.Students
                    .Include(s => s.User)
                    .Where(s => s.GroupId == groupId)
                    .OrderBy(s => s.User.FirstName)
                    .ThenBy(s => s.User.LastName)
                    .Select(s => new
                    {
                        Id = s.Id,
                        Name = $"{s.User.FirstName} {s.User.LastName}",
                        Avatar = !string.IsNullOrEmpty(s.ProfilePicture) 
                            ? $"/images/students/{Uri.EscapeDataString(s.ProfilePicture)}"
                            : "/images/default-avatar.png"
                    })
                    .ToListAsync();

                Console.WriteLine($"Found {students.Count} students for group {groupId}");
                foreach (var student in students)
                {
                    Console.WriteLine($"Student: Id={student.Id}, Name='{student.Name}', Avatar='{student.Avatar}'");
                }

                return Json(students);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetStudentsForAttendance: {ex.Message}");
                return Json(new List<object>());
            }
        }

        // DEBUG: Get All Groups with Student Count
        [HttpGet]
        public async Task<IActionResult> DebugGroups()
        {
            try
            {
                var groups = await _context.Groups
                    .Include(g => g.Students)
                        .ThenInclude(s => s.User)
                    .Select(g => new
                    {
                        Id = g.Id,
                        Name = g.Name,
                        IsActive = g.IsActive,
                        StudentCount = g.Students.Count,
                        Students = g.Students.Select(s => new
                        {
                            Id = s.Id,
                            Name = s.User != null ? $"{s.User.FirstName} {s.User.LastName}" : "No User",
                            GroupId = s.GroupId
                        }).ToList()
                    })
                    .ToListAsync();

                return Json(groups);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        // API: Start Attendance Session
        [HttpPost]
        public async Task<IActionResult> StartAttendanceSession([FromBody] AttendanceSessionRequest request)
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Json(new { success = false, message = "User not authenticated" });
                }

                // Check if there's already an active session for this group, subject, and date
                var today = DateTime.Today;
                var existingSession = await _context.AttendanceSessions
                    .FirstOrDefaultAsync(s => s.GroupId == request.GroupId &&
                                            s.SubjectId == request.SubjectId &&
                                            s.Date.Date == today);

                if (existingSession != null)
                {
                    return Json(new { success = false, message = "An attendance session already exists for this group and subject today." });
                }

                var session = new AttendanceSession
                {
                    GroupId = request.GroupId,
                    SubjectId = request.SubjectId,
                    TeacherId = request.TeacherId,
                    Date = DateTime.Today,
                    StartTime = TimeSpan.FromHours(DateTime.Now.Hour).Add(TimeSpan.FromMinutes(DateTime.Now.Minute)),
                    Name = $"Session {DateTime.Now:HH:mm}",
                    CreatedAt = DateTime.Now
                };

                _context.AttendanceSessions.Add(session);
                await _context.SaveChangesAsync();

                return Json(new { success = true, sessionId = session.Id });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error creating session: {ex.Message}" });
            }
        }

        // API: Record Attendance
        [HttpPost]
        public async Task<IActionResult> RecordAttendance([FromBody] AttendanceRecordRequest request)
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Json(new { success = false, message = "User not authenticated" });
                }

                // Get or create attendance session
                var session = await _context.AttendanceSessions.FindAsync(request.SessionId);
                if (session == null)
                {
                    return Json(new { success = false, message = "Attendance session not found" });
                }

                foreach (var studentAttendance in request.StudentAttendances)
                {
                    // Check if record already exists
                    var existingRecord = await _context.AttendanceRecords
                        .FirstOrDefaultAsync(r => r.AttendanceSessionId == request.SessionId &&
                                                r.StudentId == studentAttendance.StudentId);

                    if (existingRecord != null)
                    {
                        // Update existing record
                        existingRecord.Status = (AttendanceStatus)studentAttendance.Status;
                        existingRecord.Notes = studentAttendance.Notes;
                        existingRecord.RecordedAt = DateTime.Now;
                        existingRecord.RecordedById = currentUserId;
                        
                        if (studentAttendance.Status == 1) // Present
                        {
                            existingRecord.CheckInTime = DateTime.Now;
                        }
                    }
                    else
                    {
                        // Create new record
                        var record = new AttendanceRecord
                        {
                            StudentId = studentAttendance.StudentId,
                            AttendanceSessionId = request.SessionId,
                            Status = (AttendanceStatus)studentAttendance.Status,
                            Notes = studentAttendance.Notes,
                            RecordedById = currentUserId,
                            RecordedAt = DateTime.Now
                        };

                        if (studentAttendance.Status == 1) // Present
                        {
                            record.CheckInTime = DateTime.Now;
                        }

                        _context.AttendanceRecords.Add(record);
                    }
                }

                // Update session end time
                session.EndTime = TimeSpan.FromHours(DateTime.Now.Hour).Add(TimeSpan.FromMinutes(DateTime.Now.Minute));
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Attendance recorded successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error recording attendance: {ex.Message}" });
            }
        }

        // API: Get Attendance History for Group
        [HttpGet]
        public async Task<IActionResult> GetAttendanceHistory(int groupId, int? subjectId = null)
        {
            try
            {
                var query = _context.AttendanceSessions
                    .Include(s => s.Group)
                    .Include(s => s.Subject)
                    .Include(s => s.Teacher!)
                        .ThenInclude(t => t.User)
                    .Include(s => s.AttendanceRecords)
                        .ThenInclude(r => r.Student)
                    .Where(s => s.GroupId == groupId);

                if (subjectId.HasValue)
                {
                    query = query.Where(s => s.SubjectId == subjectId);
                }

                var sessions = await query
                    .OrderByDescending(s => s.Date)
                    .ThenByDescending(s => s.StartTime)
                    .Take(10) // Latest 10 sessions
                    .Select(s => new
                    {
                        Id = s.Id,
                        Date = s.Date.ToString("yyyy-MM-dd"),
                        StartTime = s.StartTime.ToString(@"hh\:mm"),
                        EndTime = s.EndTime.ToString(@"hh\:mm"),
                        Group = s.Group!.Name,
                        Subject = s.Subject!.Name,
                        Teacher = s.Teacher != null && s.Teacher.User != null ? $"{s.Teacher.User.FirstName} {s.Teacher.User.LastName}" : "N/A",
                        TotalStudents = s.AttendanceRecords.Count,
                        PresentCount = s.AttendanceRecords.Count(r => r.Status == AttendanceStatus.Present),
                        AbsentCount = s.AttendanceRecords.Count(r => r.Status == AttendanceStatus.Absent),
                        LateCount = s.AttendanceRecords.Count(r => r.Status == AttendanceStatus.Late)
                    })
                    .ToListAsync();

                return Json(sessions);
            }
            catch (Exception)
            {
                return Json(new List<object>());
            }
        }
    }

    // Request models for API endpoints
    public class AttendanceSessionRequest
    {
        public int GroupId { get; set; }
        public int SubjectId { get; set; }
        public int? TeacherId { get; set; }
    }

    public class AttendanceRecordRequest
    {
        public int SessionId { get; set; }
        public List<StudentAttendanceData> StudentAttendances { get; set; } = new List<StudentAttendanceData>();
    }

    public class StudentAttendanceData
    {
        public int StudentId { get; set; }
        public int Status { get; set; } // 1=Present, 2=Absent, 3=Late, 4=Excused
        public string? Notes { get; set; }
    }
}

