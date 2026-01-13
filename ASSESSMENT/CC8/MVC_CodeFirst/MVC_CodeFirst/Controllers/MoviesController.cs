using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_CodeFirst.Models;
using System.Data.Entity;
using MVC_CodeFirst.Repository;

namespace MVC_CodeFirst.Controllers
{
    public class MoviesController : Controller
    {
         IMoviesRepository repo = new MoviesRepository();
        // GET: Movies
        public ActionResult Index()
        {
            var movies = repo.GetAll();
            return View(movies); 
        }


        public ActionResult Create()
        {
            return View(new Movies { DateofRelease = DateTime.Today });
        }

        [HttpPost]
        public ActionResult Create(Movies movie)
        {
            if (!ModelState.IsValid) return View(movie);
            repo.Add(movie); repo.Save();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var movie = repo.GetById(id);
            if (movie == null) return HttpNotFound();
            return View(movie);
        }

        [HttpPost]
        public ActionResult Edit(Movies movie)
        {
            if (!ModelState.IsValid) return View(movie);
            repo.Update(movie); repo.Save();
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id)
        {
            var movie = repo.GetById(id);
            if (movie == null) return HttpNotFound();
            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            repo.Delete(id); repo.Save();
            return RedirectToAction("Index");
        }
        public ActionResult ListByYear(int year = 2025)
        {
            ViewBag.Year = year;
            var movies = repo.GetByYear(year);
            return View(movies);
        }
        public ActionResult ListByDirector(string director = "James cameron")
        {
            ViewBag.Director = director;
            var movies = repo.GetByDirector(director);
            return View(movies);
        }





    }
}