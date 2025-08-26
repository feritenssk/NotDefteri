using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using NotDefteri.Models;
using System.Text.Json;
using System.Runtime.InteropServices;

namespace not_defyeri.Data
{
   public class JsonNoteRepository : INoteRepository

    {
        private readonly string _filePath;
        private readonly List<Note> _notes = new List<Note>();
        public JsonNoteRepository()
        {
            _filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "NotDefteri",
                "notes.json"
                );
            var folder = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            if(!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
            var json = File.ReadAllText(_filePath);
            var loaded = JsonSerializer.Deserialize<List<Note>>(json) ?? new List<Note>();
            _notes.Clear();
             _notes.AddRange(loaded);
        }
        public List<Note> GetAll()
        {
            return new List<Note>(_notes);
        }

        public NotDefteri.Models.Note GetById(Guid id)
        {
            return _notes.Find(x => x.Id == id);
        }

        public void Add(NotDefteri.Models.Note note)
        {
            note.Id = Guid.NewGuid();
            note.CreatedaAt = DateTime.Now;
            _notes.Add(note);
            SaveChanges();
        }

        public void Update(NotDefteri.Models.Note note)
        {
            var existing = _notes.Find(x=>x.Id == note.Id);
            if (existing == null) return;
            existing.Title = note.Title;
            existing.Content = note.Content;
            existing.UpdatedAd = note.UpdatedAd;
            SaveChanges();
        }

        public void Delete(Guid id)
        {
            _notes.RemoveAll(x => x.Id == id);
            SaveChanges();
        }

        public void SaveChanges()
        {
            var json = System.Text.Json.JsonSerializer.Serialize(_notes, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        

    }
}
