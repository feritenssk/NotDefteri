using NotDefteri.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace not_defyeri.Data
{
    public interface INoteRepository
    {
        List<Note> GetAll();
        Note GetById(Guid id);
        void Add(Note note);
        void Update(Note note);
        void Delete(Guid id);
        void SaveChanges();
    }
}
