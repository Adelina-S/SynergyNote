using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SynergyNote.Models;

namespace SynergyNote.DAO.Interfaces
{
    public interface INoteRepository
    {
        Task<List<Note>> GetFilteredNotes(string selectedEvent, DateTime? startDate, DateTime? endDate, string textFilter, int skip, int take);
        Task<Note> GetNoteByIdAsync(int id);
        Task<Note> CreateNoteAsync(Note note);
        Task UpdateNoteAsync(Note note);
        Task DeleteNoteAsync(int id);
    }
}
