using CRUDWithRazorPages.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.NETCore;

namespace Student_Management_Student.Pages.Reports
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : Microsoft.AspNetCore.Mvc.RazorPages.PageModel
    {
        private readonly App_database _db;
        private readonly IWebHostEnvironment _env;

        public IndexModel(App_database db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<Microsoft.AspNetCore.Mvc.IActionResult> OnGetDownloadAsync()
        {
            var reportPath = Path.Combine(_env.ContentRootPath, "report", "student management system.rdlc");
            if (!System.IO.File.Exists(reportPath))
                return NotFound("Report file not found: " + reportPath);

            // Data for DataSet1: Student list
            var students = await _db.Students.AsNoTracking().OrderBy(s => s.LastName).ToListAsync();

            var report = new LocalReport();
            report.ReportPath = reportPath;
            report.DataSources.Add(new ReportDataSource("DataSet1", students));

            // Render as PDF
            string mimeType, encoding, fileNameExtension;
            string[] streams;
            Warning[] warnings;
            byte[] pdf = report.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return File(pdf, mimeType, "StudentReport.pdf");
        }

        public async Task<Microsoft.AspNetCore.Mvc.IActionResult> OnGetDownloadCoursesAsync()
        {
            var reportPath = Path.Combine(_env.ContentRootPath, "report", "CoursesReport.rdlc");
            if (!System.IO.File.Exists(reportPath))
                return NotFound("Report file not found: " + reportPath);

            var courses = await _db.Courses.AsNoTracking().OrderBy(c => c.Code).ToListAsync();

            var report = new LocalReport();
            report.ReportPath = reportPath;
            report.DataSources.Add(new ReportDataSource("DataSet1", courses));

            string mimeType, encoding, fileNameExtension;
            string[] streams;
            Warning[] warnings;
            byte[] pdf = report.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return File(pdf, mimeType, "CoursesReport.pdf");
        }
    }
}
