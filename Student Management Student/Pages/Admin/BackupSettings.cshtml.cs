using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Student_Management_Student.Services;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace Student_Management_Student.Pages.Admin
{
    [Authorize(Policy = "Permission:backup.manage")]
    public class BackupSettingsModel : PageModel
    {
        private readonly BackupService _backup;

        public BackupSettingsModel(BackupService backup) => _backup = backup;

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public StudentManagementSystem.Models.BackupSettings? Current { get; set; }
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Display(Name = "Enable automatic backups")]
            public bool Enabled { get; set; }

            [Required(ErrorMessage = "Backup folder is required.")]
            [Display(Name = "Backup folder")]
            public string BackupPath { get; set; } = string.Empty;

            [Required(ErrorMessage = "Backup time is required.")]
            [Display(Name = "Backup time")]
            [DataType(DataType.Time)]
            public TimeSpan BackupTime { get; set; } = new TimeSpan(2, 0, 0);

            [Required]
            [Display(Name = "Frequency")]
            public string Frequency { get; set; } = "Daily";

            [Display(Name = "Day of week (Weekly)")]
            public DayOfWeek? BackupDayOfWeek { get; set; }

            [Range(1, 31, ErrorMessage = "Day of month must be 1-31.")]
            [Display(Name = "Day of month (Monthly)")]
            public int? BackupDayOfMonth { get; set; }
        }

        public async Task OnGetAsync()
        {
            Current = await _backup.GetSettingsAsync();
            Input = new InputModel
            {
                Enabled = Current.Enabled,
                BackupPath = Current.BackupPath,
                BackupTime = Current.BackupTime,
                Frequency = Current.Frequency,
                BackupDayOfWeek = Current.BackupDayOfWeek,
                BackupDayOfMonth = Current.BackupDayOfMonth
            };
            if (TempData["SuccessMessage"] != null) SuccessMessage = TempData["SuccessMessage"]!.ToString();
            if (TempData["ErrorMessage"] != null) ErrorMessage = TempData["ErrorMessage"]!.ToString();
        }

        public async Task<IActionResult> OnPostSaveAsync()
        {
            Current = await _backup.GetSettingsAsync();
            if (!ModelState.IsValid) return Page();

            if (Input.Frequency == "Weekly" && Input.BackupDayOfWeek == null)
            {
                ModelState.AddModelError("Input.BackupDayOfWeek", "Choose a day of week for Weekly frequency.");
                return Page();
            }
            if (Input.Frequency == "Monthly" && Input.BackupDayOfMonth == null)
            {
                ModelState.AddModelError("Input.BackupDayOfMonth", "Choose a day of month for Monthly frequency.");
                return Page();
            }

            Current.Enabled = Input.Enabled;
            Current.BackupPath = Input.BackupPath.Trim();
            Current.BackupTime = Input.BackupTime;
            Current.Frequency = Input.Frequency;
            Current.BackupDayOfWeek = Input.BackupDayOfWeek;
            Current.BackupDayOfMonth = Input.BackupDayOfMonth;
            // settings entity is tracked by GetSettingsAsync's context? No — new scope per request, but Current came from same _backup/_db scope, so just save:
            await _backup.SaveSettingsAsync(Current);

            TempData["SuccessMessage"] = "Backup settings saved.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostBackupNowAsync()
        {
            var (success, message) = await _backup.RunBackupAsync();
            if (success) TempData["SuccessMessage"] = $"Backup created: {message}";
            else TempData["ErrorMessage"] = message;
            return RedirectToPage();
        }

        /// <summary>
        /// Server-side folder browser for the Browse button (Admin only via page policy).
        /// GET ?handler=Browse&path=C:\... — empty path returns drives.
        /// </summary>
        public IActionResult OnGetBrowse(string? path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path))
                {
                    var drives = DriveInfo.GetDrives()
                        .Where(d => d.IsReady)
                        .Select(d => new { name = d.Name, path = d.RootDirectory.FullName });
                    return new JsonResult(new { current = "", parent = (string?)null, dirs = drives });
                }
                var dir = new DirectoryInfo(Path.GetFullPath(path));
                if (!dir.Exists) return new JsonResult(new { error = "Folder does not exist." });
                var dirs = dir.GetDirectories()
                    .Where(d => (d.Attributes & FileAttributes.Hidden) == 0)
                    .OrderBy(d => d.Name)
                    .Select(d => new { name = d.Name, path = d.FullName });
                return new JsonResult(new { current = dir.FullName, parent = dir.Parent?.FullName, dirs });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { error = ex.Message });
            }
        }
    }
}
