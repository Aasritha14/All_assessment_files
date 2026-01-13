using MVC_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MVC_CodeFirst.Repository
{
    public class MoviesRepository : IMoviesRepository
    {
        MoviesDbContext dbContext = new MoviesDbContext();

        public IEnumerable<Movies> GetAll() => dbContext.Movies.ToList();
        public Movies GetById(int id) => dbContext.Movies.Find(id);
        public void Add(Movies movie) => dbContext.Movies.Add(movie);
        public void Update(Movies movie) => dbContext.Entry(movie).State = EntityState.Modified;
        public void Delete(int id)
        {
            var m = dbContext.Movies.Find(id);
            if (m != null) dbContext.Movies.Remove(m);
        }
        public IEnumerable<Movies> GetByYear(int year) =>
            dbContext.Movies.Where(m => m.DateofRelease.Year == year).ToList();

        public IEnumerable<Movies> GetByDirector(string director) =>
            dbContext.Movies.Where(m => m.DirectorName == director).ToList();

        public void Save() => dbContext.SaveChanges();
    }

}
