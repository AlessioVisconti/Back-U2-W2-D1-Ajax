using Microsoft.AspNetCore.Mvc;
using Back_U2_W2_D1_Ajax.Models.Entities;

public class StudenteController : Controller
{
    private readonly StudenteService _service;

    public StudenteController(StudenteService service)
    {
        _service = service;
    }

    // Mostra la lista studenti
    public async Task<IActionResult> Index()
    {
        var studenti = await _service.GetAllAsync();
        return View(studenti);
    }

    // Restituisce la partial view del form per il modale
    public IActionResult Create()
    {
        return PartialView("_CreatePartial", new Studente());
    }

    // Salva lo studente
    [HttpPost]
    public async Task<IActionResult> Create(Studente studente)
    {
        if (!ModelState.IsValid)
        {
            
            return PartialView("_CreatePartial", studente);
        }

        studente.Id = Guid.NewGuid();
        await _service.AddAsync(studente);

        // Dopo il salvataggio, reindirizza all'Index
        return RedirectToAction("Index");
    }
}