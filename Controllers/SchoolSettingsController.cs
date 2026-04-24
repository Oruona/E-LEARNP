using E_LEARNP.Data;
using E_LEARNP.Models;
using E_LEARNP.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class SchoolSettingsController : Controller
{
    private readonly ELContext _context;

    public SchoolSettingsController(ELContext context)
    {
        _context = context;
    }

    // GET: /SchoolSettings/Edit/3
    public async Task<IActionResult> Edit(int schoolId)
    {
        var school = await _context.Schools.FindAsync(schoolId);
        if (school == null) return NotFound();

        var settings = await _context.SchoolSettings
            .FirstOrDefaultAsync(s => s.SchoolId == schoolId);

        var vm = new SchoolSettingsViewModel
        {
            SchoolId = schoolId,
            SchoolName = school.Name,
            WhatsAppToken = settings?.WhatsAppToken,
            WhatsAppPhoneNumberId = settings?.WhatsAppPhoneNumberId,
            WhatsAppBusinessNumber = settings?.WhatsAppBusinessNumber
        };

        return View(vm);
    }

    // POST: /SchoolSettings/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SchoolSettingsViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var settings = await _context.SchoolSettings
            .FirstOrDefaultAsync(s => s.SchoolId == model.SchoolId);

        if (settings == null)
        {
            settings = new SchoolSettings
            {
                SchoolId = model.SchoolId
            };
            _context.SchoolSettings.Add(settings);
        }

        settings.WhatsAppToken = model.WhatsAppToken;
        settings.WhatsAppPhoneNumberId = model.WhatsAppPhoneNumberId;
        settings.WhatsAppBusinessNumber = model.WhatsAppBusinessNumber;

        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Schools");
    }
}
