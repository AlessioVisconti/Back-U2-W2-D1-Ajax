using Back_U2_W2_D1_Ajax.Models.Entities;
using Microsoft.EntityFrameworkCore;

public class StudenteService
{
    private readonly BackLibraryDbContext _context;

    public StudenteService(BackLibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Studente>> GetAllAsync()
    {
        return await _context.Studente
            .OrderBy(s => s.Cognome)
            .ToListAsync();
    }

    public async Task AddAsync(Studente studente)
    {
        await _context.Studente.AddAsync(studente);
        await _context.SaveChangesAsync();
    }
}
