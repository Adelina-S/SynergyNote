using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SynergyNote.DAO.Interfaces;
using SynergyNote.Models;

namespace SynergyNote.DAO.Repositories
{
    public class NoteSQLiteRepo : INoteRepository
    {
        private readonly SQLiteDBContext _context;
        public NoteSQLiteRepo(SQLiteDBContext context)
        {
            _context = context;
        }
        public async Task<Note> GetNoteByIdAsync(int id)
        {
            return await _context.Notes
                .Include(n => n.EventType)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<Note> CreateNoteAsync(Note note)
        {
            try
            {
                note.CreatedAt = DateTime.Now;
                note.UpdatedAt = DateTime.Now;

                _context.Notes.Add(note);
                await _context.SaveChangesAsync();
                return note;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task UpdateNoteAsync(Note note)
        {
            note.UpdatedAt = DateTime.Now;
            _context.Notes.Update(note);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteNoteAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note != null)
            {
                _context.Notes.Remove(note);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<Note>> GetFilteredNotes(string selectedEvent, DateTime? startDate, DateTime? endDate, string textFilter, int skip, int take)
        {
            IQueryable<Note> query = _context.Notes;
            if (string.IsNullOrEmpty(selectedEvent) == false && selectedEvent!=" ")
                query = query.Where(t => t.EventType == selectedEvent);
            if (startDate != null)
                query = query.Where(t => t.EventTime >= new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day));
            if (endDate != null)
                query = query.Where(t => t.EventTime <= new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59));
            if (string.IsNullOrEmpty(textFilter) == false)
                query = query.Where(t => t.Title.Contains(textFilter) || t.Content.Contains(textFilter));
            return await query
               .OrderByDescending(n => n.EventTime)
               .Skip(skip)
               .Take(take)
               .ToListAsync();
        }
    }
}
