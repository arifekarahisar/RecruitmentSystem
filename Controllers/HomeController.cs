using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RecruitmentSystem2.Models;

namespace RecruitmentSystem2.Controllers
{
    public class HomeController : Controller
    {

        RecruitmentSystemDBCon dbCon = new RecruitmentSystemDBCon();
        
        public ActionResult OnGoingEntries()
        {
            List<open_position> positionList = dbCon.open_position.ToList();
            List<open_position> activeList = dbCon.open_position.Where(position => position.active_flag).ToList();
            return View(activeList);
        }

        [Route("AddNewEntry")]
        [HttpGet]
        public ActionResult AddNewEntry()
        {
            return View();
        }

        [Route("AddNewEntry")]
        [HttpPost]
        public ActionResult AddNewEntry(open_position newEntry)
        {
            newEntry.active_flag = true;
            dbCon.open_position.Add(newEntry);
            dbCon.SaveChanges();

            return RedirectToAction("OnGoingEntries", "Home");
        }

        [Route("UpdateEntry")]
        public ActionResult UpdateEntry()
        {
            List<open_position> positionList = dbCon.open_position.ToList();
            return View(positionList);
        }

        [Route("AllEntries")]
        public ActionResult AllEntries()
        {
            List<open_position> allEntry = dbCon.open_position.ToList();

            return View(allEntry);
        }

        [Route("Home/Delete/{deletedID}")]
        public ActionResult Delete(int deletedID)
        {
            if(deletedID != 0)
            {
                open_position deleteEntry = dbCon.open_position.Find(deletedID);

                if (deleteEntry == null)
                {
                    return HttpNotFound();
                }

                dbCon.open_position.Find(deletedID).active_flag = false;
                dbCon.SaveChanges();
            }

            return RedirectToAction("OnGoingEntries", "Home");
        }

        [Route("Home/Edit/{editID}")]
        [HttpGet]
        public ActionResult Edit(int editID)
        {
            open_position editEntry = dbCon.open_position.Find(editID);
            if(editEntry == null)
            {
                return HttpNotFound();
            }

            return View("EditForm", editEntry);
        }

        [Route("Home/Edit/{editID}")]
        [HttpPost]
        public ActionResult Edit(open_position editedEntry)
        {
            if (dbCon.open_position.Find(editedEntry.entry_id) == null)
            {
                return HttpNotFound();
            }

            dbCon.open_position.Find(editedEntry.entry_id).edit(editedEntry);
            dbCon.SaveChanges();

            return RedirectToAction("OnGoingEntries", "Home");
        }
    }
}

