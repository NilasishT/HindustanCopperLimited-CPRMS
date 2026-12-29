using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HCLExEmployee.Models;
using System.Data.Entity;

namespace HCLExEmployee.Controllers
{
    public class UserMenuController : BaseController
    {
        //
        // GET: /UserMenu/

        HCLExEmployeeContext acontext = new HCLExEmployeeContext();
        public ActionResult MenuPriviledge()
        {

            if (Session["UserID"] == null || Session["UserType"].ToString() == "User")
            {
                return RedirectToAction("Login", "Admin");
            }

            ViewBag.UserDDL = new SelectList(acontext.tbl_mstUser.ToList().Where(x => x.strUserType == "User").ToList(), "pk_intUserId", "strUserName");
            return View();
        }

        [HttpPost]
        public ActionResult MenuPriviledge(FormCollection form)
        {
            string id = form["UserDDL"];
            ViewBag.UserDDL = new SelectList(acontext.tbl_mstUser.ToList().Where(x => x.strUserType == "User").ToList(), "pk_intUserId", "strUserName", id);
            TempData["userId"] = id;
            return View();
        }

        #region UserMenu
        public JsonResult GetUserMenu(int? userId)
        {
            //int userId=Convert.ToInt32(Session["UserId"]);
            //int userId = Convert.ToInt32(Request["userId"]);
            var vv = GetMenuWithFullMenuPath(userId).OrderBy(x => x.bitIsVisible == true);
            return new JsonResult { Data = vv, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        [HttpPost]
        public ActionResult SaveMenuRight(int intUserId, int intMenuId, string operation)
        {

            string message = "";

            try
            {


                if (operation == "insert")
                {


                    var userMenu = new tbl_userMenu();
                    userMenu.fk_intMenuId = intMenuId;
                    userMenu.fk_intUserId = intUserId;
                    userMenu.bitViewRight = 1;
                    acontext.tbl_userMenu.Add(userMenu);
                    acontext.SaveChanges();
                }
                else
                {
                    var userMenu = (from r in acontext.tbl_userMenu
                                    where r.fk_intMenuId == intMenuId && r.fk_intUserId == intUserId
                                    select r).FirstOrDefault();
                    acontext.tbl_userMenu.Remove(userMenu);
                    acontext.SaveChanges();
                }
                message = "success";
            }
            catch (Exception)
            {
                message = "fail";
            }

            return Json(new { status = message });

        }

        [HttpPost]
        public ActionResult UpdateCreateRight(int intUserId, int intMenuId, string operation)
        {

            string message = "";

            try
            {
                if (operation == "insert")
                {
                    //var getUserMenu = objContext.tbl_userMenu.Find(intUserId);
                    var userMenu = (from r in acontext.tbl_userMenu
                                    where r.fk_intMenuId == intMenuId && r.fk_intUserId == intUserId
                                    select r).FirstOrDefault();
                    userMenu.bitCreateRight = 1;
                    acontext.Entry(userMenu).State = EntityState.Modified;
                    acontext.SaveChanges();

                }
                else
                {
                    var userMenu = (from r in acontext.tbl_userMenu
                                    where r.fk_intMenuId == intMenuId && r.fk_intUserId == intUserId
                                    select r).FirstOrDefault();
                    userMenu.bitCreateRight = 0;
                    acontext.Entry(userMenu).State = EntityState.Modified;
                    acontext.SaveChanges();
                }
                message = "success";
            }
            catch (Exception)
            {
                message = "fail";
            }

            return Json(new { status = message });

        }
        [HttpPost]
        public ActionResult UpdateEditRight(int intUserId, int intMenuId, string operation)
        {

            string message = "";

            try
            {
                if (operation == "insert")
                {
                    //var getUserMenu = objContext.tbl_userMenu.Find(intUserId);
                    var userMenu = (from r in acontext.tbl_userMenu
                                    where r.fk_intMenuId == intMenuId && r.fk_intUserId == intUserId
                                    select r).FirstOrDefault();
                    userMenu.bitEditRight = 1;
                    acontext.Entry(userMenu).State = EntityState.Modified;
                    acontext.SaveChanges();

                }
                else
                {
                    var userMenu = (from r in acontext.tbl_userMenu
                                    where r.fk_intMenuId == intMenuId && r.fk_intUserId == intUserId
                                    select r).FirstOrDefault();
                    userMenu.bitEditRight = 0;
                    acontext.Entry(userMenu).State = EntityState.Modified;
                    acontext.SaveChanges();
                }
                message = "success";
            }
            catch (Exception)
            {
                message = "fail";
            }

            return Json(new { status = message });

        }

        [HttpPost]
        public ActionResult UpdateDeleteRight(int intUserId, int intMenuId, string operation)
        {

            string message = "";

            try
            {
                if (operation == "insert")
                {
                    //var getUserMenu = objContext.tbl_userMenu.Find(intUserId);
                    var userMenu = (from r in acontext.tbl_userMenu
                                    where r.fk_intMenuId == intMenuId && r.fk_intUserId == intUserId
                                    select r).FirstOrDefault();
                    userMenu.bitDeleteRight = 1;
                    acontext.Entry(userMenu).State = EntityState.Modified;
                    acontext.SaveChanges();

                }
                else
                {
                    var userMenu = (from r in acontext.tbl_userMenu
                                    where r.fk_intMenuId == intMenuId && r.fk_intUserId == intUserId
                                    select r).FirstOrDefault();
                    userMenu.bitDeleteRight = 0;
                    acontext.Entry(userMenu).State = EntityState.Modified;
                    acontext.SaveChanges();
                }
                message = "success";
            }
            catch (Exception)
            {
                message = "fail";
            }

            return Json(new { status = message });

        }

        #endregion

    }
}
