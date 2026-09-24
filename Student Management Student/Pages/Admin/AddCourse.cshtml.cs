using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Student_Management_Student.Services;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Student_Management_Student.Pages.Admin
{
    [Authorize(Policy = "Permission:courses.manage")]
    public class AddCourseModel : PageModel
    {
        private readonly AdminCourseService _courseService;

        public AddCourseModel(AdminCourseService courseService)
        {
            _courseService = courseService;
        }

        [BindProperty]
        public CourseInputModel Input { get; set; } = new();

        [BindProperty]
        public IFormFile? UploadFile { get; set; }

        public List<string> Errors { get; set; } = new();
        public List<string> UploadErrors { get; set; } = new();
        public string? UploadSuccessMessage { get; set; }

        public class CourseInputModel
        {
            [Required(ErrorMessage = "Course code is required.")]
            [StringLength(20)]
            [Display(Name = "Course Code")]
            public string Code { get; set; } = string.Empty;

            [Required(ErrorMessage = "Course name is required.")]
            [StringLength(100)]
            [Display(Name = "Course Name")]
            public string Name { get; set; } = string.Empty;

            [Display(Name = "Description")]
            public string Description { get; set; } = string.Empty;

            [Required]
            [Range(1, 12, ErrorMessage = "Credits must be between 1 and 12.")]
            [Display(Name = "Credits")]
            public int Credits { get; set; } = 3;

            [Display(Name = "Instructor")]
            public string Instructor { get; set; } = string.Empty;

            [Display(Name = "Schedule")]
            public string Schedule { get; set; } = string.Empty;

            [Display(Name = "Room")]
            public string Room { get; set; } = string.Empty;

            [Required]
            [Range(1, 500, ErrorMessage = "Capacity must be between 1 and 500.")]
            [Display(Name = "Capacity")]
            public int Capacity { get; set; } = 30;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var (success, errors) = await _courseService.CreateCourseAsync(
                Input.Code, Input.Name, Input.Description, Input.Credits,
                Input.Instructor, Input.Schedule, Input.Room, Input.Capacity);

            if (!success)
            {
                Errors = errors;
                return Page();
            }

            TempData["SuccessMessage"] = $"Course '{Input.Code}' added successfully!";
            return RedirectToPage("/Admin/Dashboard");
        }

        public async Task<IActionResult> OnPostUploadAsync()
        {
            if (UploadFile == null || UploadFile.Length == 0)
            {
                UploadErrors = new List<string> { "Please select a CSV or Excel file." };
                return Page();
            }

            var ext = Path.GetExtension(UploadFile.FileName).ToLowerInvariant();
            if (ext != ".csv" && ext != ".xlsx" && ext != ".xls")
            {
                UploadErrors = new List<string> { "Only .csv, .xlsx and .xls files are supported." };
                return Page();
            }

            if (UploadFile.Length > 5 * 1024 * 1024)
            {
                UploadErrors = new List<string> { "File too large (max 5 MB)." };
                return Page();
            }

            var rows = new List<Dictionary<string, string>>();
            try
            {
                if (ext == ".csv")
                    rows = await ParseCsvAsync(UploadFile);
                else
                    rows = ParseExcel(UploadFile);
            }
            catch (Exception ex)
            {
                UploadErrors = new List<string> { $"Failed to read file: {ex.Message}" };
                return Page();
            }

            if (!rows.Any())
            {
                UploadErrors = new List<string> { "File contains no data rows." };
                return Page();
            }

            var imported = 0;
            var errors = new List<string>();
            int rowNum = 1; // header is row 1
            foreach (var row in rows)
            {
                rowNum++;
                string Get(string key) => row.TryGetValue(key, out var v) ? v?.Trim() ?? "" : "";

                var code = Get("code");
                var name = Get("name");
                var description = Get("description");
                var creditsStr = Get("credits");
                var instructor = Get("instructor");
                var schedule = Get("schedule");
                var room = Get("room");
                var capacityStr = Get("capacity");

                if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
                {
                    errors.Add($"Row {rowNum}: Code and Name are required.");
                    continue;
                }
                if (!int.TryParse(creditsStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out var credits) || credits < 1 || credits > 12)
                {
                    errors.Add($"Row {rowNum} ({code}): Credits must be 1-12.");
                    continue;
                }
                if (!int.TryParse(capacityStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out var capacity) || capacity < 1 || capacity > 500)
                {
                    errors.Add($"Row {rowNum} ({code}): Capacity must be 1-500.");
                    continue;
                }

                var (success, svcErrors) = await _courseService.CreateCourseAsync(
                    code, name, description, credits, instructor, schedule, room, capacity);
                if (success) imported++;
                else errors.Add($"Row {rowNum} ({code}): {string.Join("; ", svcErrors)}");
            }

            UploadErrors = errors;
            if (imported > 0 && !errors.Any())
            {
                TempData["SuccessMessage"] = $"{imported} course(s) imported successfully.";
                return RedirectToPage("/Admin/Dashboard");
            }
            if (imported > 0) UploadSuccessMessage = $"{imported} course(s) imported successfully.";
            return Page();
        }

        private static async Task<List<Dictionary<string, string>>> ParseCsvAsync(IFormFile file)
        {
            var rows = new List<Dictionary<string, string>>();
            using var reader = new StreamReader(file.OpenReadStream());
            var headerLine = await reader.ReadLineAsync();
            if (headerLine == null) return rows;
            var headers = SplitCsvLine(headerLine).Select(h => h.Trim().ToLowerInvariant()).ToList();
            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var values = SplitCsvLine(line);
                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < headers.Count; i++)
                    dict[headers[i]] = i < values.Count ? values[i] : "";
                rows.Add(dict);
            }
            return rows;
        }

        private static List<Dictionary<string, string>> ParseExcel(IFormFile file)
        {
            var rows = new List<Dictionary<string, string>>();
            using var stream = file.OpenReadStream();
            using var wb = new XLWorkbook(stream);
            var ws = wb.Worksheets.First();
            var headerRow = ws.FirstRowUsed();
            if (headerRow == null) return rows;
            var headers = headerRow.CellsUsed().Select(c => c.GetString().Trim().ToLowerInvariant()).ToList();
            foreach (var row in ws.RowsUsed().Skip(1))
            {
                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                var cells = row.Cells().ToList();
                for (int i = 0; i < headers.Count; i++)
                {
                    var val = i < cells.Count ? cells[i].GetString() : "";
                    dict[headers[i]] = val;
                }
                // skip fully empty rows
                if (dict.Values.All(string.IsNullOrWhiteSpace)) continue;
                rows.Add(dict);
            }
            return rows;
        }

        private static List<string> SplitCsvLine(string line)
        {
            var result = new List<string>();
            var current = new System.Text.StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else current.Append(c);
            }
            result.Add(current.ToString());
            return result;
        }
    }
}
