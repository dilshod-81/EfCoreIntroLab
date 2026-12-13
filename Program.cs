// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using EfCoreIntroLab;
using Microsoft.EntityFrameworkCore;

using var db = new AppDbContext();

// Ma'lumotlar bazasi va jadvallarni mavjud bo'lmasa yaratish
db.Database.EnsureCreated();

// 1. CREATE (Yangi yozuv qo'shish)
if (!await db.Students.AnyAsync())
{
    db.Students.AddRange(
        new Student { FullName = "Aziza Karimova", GroupCode = "DI-24-01", CourseYear = 2 },
        new Student { FullName = "Jasur Rustamov", GroupCode = "DI-24-01", CourseYear = 2 },
        new Student { FullName = "Madina Sobirova", GroupCode = "DI-24-02", CourseYear = 2 },
        new Student { FullName = "Amina Sobirova", GroupCode = "23-satt-01", CourseYear = 4 }
    );
    await db.SaveChangesAsync();
    Console.WriteLine("Boshlang'ich yozuvlar qo'shildi.");
}

// 2. READ (Barcha yozuvlarni o'qish)
Console.WriteLine("\n--- Talabalar ro'yxati ---");
var students = await db.Students.ToListAsync();
foreach (var s in students)
{
    Console.WriteLine($"{s.Id} | {s.FullName} | Guruh: {s.GroupCode} | Kurs: {s.CourseYear}");
}

// 3. UPDATE (Yozuvni yangilash)
var firstStudent = await db.Students.FirstOrDefaultAsync();
if (firstStudent is not null)
{
    firstStudent.GroupCode = "DI-24-02";
    await db.SaveChangesAsync();
    Console.WriteLine($"\nYangilandi: {firstStudent.FullName} -> {firstStudent.GroupCode}");
}

// 4. DELETE (Yozuvni o'chirish)
var targetToDelete = await db.Students
    .FirstOrDefaultAsync(s => s.FullName == "Madina Sobirova");

if (targetToDelete is not null)
{
    db.Students.Remove(targetToDelete);
    await db.SaveChangesAsync();
    Console.WriteLine($"\nO'chirildi: {targetToDelete.FullName}");
}