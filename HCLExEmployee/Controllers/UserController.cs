using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using HCLExEmployee.Models;
using System.Data.Entity;
using HCLExEmployee.GlobalClass;

namespace HCLExEmployee.Controllers
{
    public class UserController : BaseController
    {
        //
        // GET: /User/

        HCLExEmployeeContext acontext = new HCLExEmployeeContext();


        #region User
        public ActionResult User(int? id)
        {
            if (Session["UserID"] == null || Session["UserType"].ToString() == "User")
            {
                return RedirectToAction("Login", "Admin");
            }
            int editId = 0;

            if (id != null)
            {
                editId = (int)id;
                tbl_mstAdminUser oRecords = acontext.tbl_mstAdminUser.Find(editId);
                ViewBag.strUserType = new SelectList(Utility.GetUserType(), oRecords.strUserType);
                if (Session["UserType"].ToString() == "Admin")
                {
                    ViewBag.strUserType = new SelectList(Utility.GetAdminUserType(), oRecords.strUserType);
                }
                return View(oRecords);
            }
            else
            {

                tbl_mstAdminUser oRecords = acontext.tbl_mstAdminUser.Find(editId);
                ViewBag.strUserType = new SelectList(Utility.GetUserType());
                if (Session["UserType"].ToString() == "Admin")
                {
                    ViewBag.strUserType = new SelectList(Utility.GetAdminUserType());
                }
                return View(oRecords);

            }

        }

        #region User Create
        [HttpPost]
        public JsonResult User(tbl_mstAdminUser User)
        {
            StatusResponse Status = new StatusResponse();
            try
            {
                int recordCount = acontext.tbl_mstUser.Where(x => x.strEmail == User.strAdminUserEmail || x.strUserId == User.strUserId).ToList().Count();

                if (User.pk_intAdminId == 0 && recordCount == 0)
                {
                    User.dtEntryDate = DateTime.UtcNow + TimeSpan.Parse("05:30:00");
                    User.strAdminUserPwd = Utility.Encrypt(User.strAdminUserPwd);
                    acontext.tbl_mstAdminUser.Add(User);
                    acontext.SaveChanges();

                    Status.ExMessage = "";
                    Status.IsSuccess = true;
                    Status.Message = "Record saved successfully...";
                }
                else if (User.pk_intAdminId > 0 && recordCount <= 1)
                {
                    int UserId = (int)User.pk_intAdminId;
                    var OMas = acontext.tbl_mstAdminUser.Find(UserId);
                    OMas.strAdminUserName = User.strAdminUserName;
                    //OMas.strUserPwd = User.strUserPwd;
                    OMas.strAdminUserPwd = Utility.Encrypt(User.strAdminUserPwd);
                    OMas.strUserType = User.strUserType;
                    OMas.strUserId = User.strUserId;
                    OMas.strAdminUserEmail = User.strAdminUserEmail;
                    OMas.dtEntryDate = User.dtEntryDate;
                    OMas.IsActive = User.IsActive;
                    acontext.Entry(OMas).State = EntityState.Modified;
                    acontext.SaveChanges();

                    Status.ExMessage = "";
                    Status.IsSuccess = true;
                    Status.Message = "Record updated successfully...";
                }
                else
                {
                    Status.ExMessage = "";
                    Status.IsSuccess = true;
                    Status.Message = "Error...";
                }
            }
            catch (Exception ex)
            {
                Status.Id = -1;
                Status.IsSuccess = false;
                Status.ExMessage = ex.Message;
                Status.Message = "Record not saved...";
            }
            return Json(Status, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUserList()
        {

            List<tbl_mstAdminUser> oList = acontext.tbl_mstAdminUser.Where(x => x.IsActive == true).ToList();
            return new JsonResult { Data = oList, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        #endregion



        public ActionResult UserList()
        {
            if (Session["UserID"] == null || Session["UserType"].ToString() == "User")
            {
                return RedirectToAction("Login", "Admin");
            }
            return View();
        }
        #endregion

    }
}
