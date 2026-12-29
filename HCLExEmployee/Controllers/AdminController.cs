using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using HCLExEmployee.GlobalClass;
using System.Web.Mvc;
using HCLExEmployee.Models;
using System.Web.Security;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Text;


//using System.Data.Objects.SqlClient;

namespace HCLExEmployee.Controllers
{
    public class AdminController : Controller
    {
        //
        // GET: /Admin/

        // GET: Admin
        DateTime current = DateTime.UtcNow + TimeSpan.Parse("05:30:00");
        HCLExEmployeeContext obj = new HCLExEmployeeContext();

        public void recaptcha()
        {
            Random r = new Random();
            int num1 = r.Next(1, 19);
            int num2 = r.Next(1, 9);
            Session["query"] = num1 + "+" + num2;
            Session["ans"] = num1 + num2;
        }
        public ActionResult Login()
        {
            ViewBag.fk_intOfficeMaster = new SelectList(obj.tbl_mstOfficeMaster.ToList().Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
            recaptcha();
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Login(tbl_mstAdminUser tbl_mstAdminUser, FormCollection frm)
        {
            int officecodeval;
            var loginuser = new tbl_mstAdminUser();
            if (frm["fk_intOfficeMaster"] != null && frm["fk_intOfficeMaster"] != "" && frm["strAdminUserName"] != "superadmin@gmail.com")
            {
                officecodeval = Convert.ToInt32(frm["fk_intOfficeMaster"]);
                Session["intOfficeMasterIdLogin"] = officecodeval;
                ViewBag.fk_intOfficeMaster = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode", officecodeval);
                loginuser = obj.tbl_mstAdminUser.Where(a => a.strAdminUserName.Equals(tbl_mstAdminUser.strAdminUserName) && a.strAdminUserPwd.Equals(tbl_mstAdminUser.strAdminUserPwd) && a.fk_intOfficeMaster == officecodeval && a.IsActive == true).FirstOrDefault();
            }
            else if (frm["fk_intOfficeMaster"] != null && frm["fk_intOfficeMaster"] != "" && frm["strAdminUserName"] == "superadmin@gmail.com")
            {
                officecodeval = Convert.ToInt32(frm["fk_intOfficeMaster"]);
                Session["intOfficeMasterIdLogin"] = officecodeval;
                ViewBag.fk_intOfficeMaster = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode", officecodeval);
                loginuser = obj.tbl_mstAdminUser.Where(a => a.strAdminUserName.Equals(tbl_mstAdminUser.strAdminUserName) && a.strAdminUserPwd.Equals(tbl_mstAdminUser.strAdminUserPwd) && a.IsActive == true).FirstOrDefault();
            }
            else
            {
                ViewBag.fk_intOfficeMaster = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
                loginuser = obj.tbl_mstAdminUser.Where(a => a.strAdminUserName.Equals(tbl_mstAdminUser.strAdminUserName) && a.strAdminUserPwd.Equals(tbl_mstAdminUser.strAdminUserPwd) && a.IsActive == true).FirstOrDefault();
            }
            //ViewBag.fk_intOfficeMaster = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");

            if (loginuser != null)
            {
                Session["pk_intAdminId"] = loginuser.pk_intAdminId.ToString();
                //Session["Pk_intID"] = loginuser.pk_intAdminId.ToString();
                Session["AdminDispalayName"] = loginuser.strAdminUserName.ToString();
                Session["UserName"] = loginuser.strAdminUserName.ToString();
                Session["strDesignation"] = loginuser.strDesignation.ToString();
                SessionContext.SetAuthenticationToken(Session["UserName"].ToString(), false, loginuser);
                return RedirectToAction("Dashboard");

            }
            else
            {
                //captcha
                recaptcha();
                //captcha
                ViewBag.Message = string.Format("Invalid User Name or Password.");
                return View();
            }
        }

        public ActionResult Dashboard()
        {
            if (Convert.ToInt32(Session["pk_intAdminId"]) == 0)
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        public ActionResult DashboardView()
        {
            return View();
        }

        private string SafeToLower(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            return value.ToLower();
        }

        private string SafeToUpper(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            return value.ToUpper();
        }

        #region ExEmployee Beneficiary List
        public ActionResult ExEmployeeList()
        {
            int OfficeMasterId = Convert.ToInt32(Session["intOfficeMasterIdLogin"]);

            if (Convert.ToInt32(Session["pk_intAdminId"]) == 0)
            {
                return RedirectToAction("Login");
            }
            if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["AdminDispalayName"]) != "superadmin@gmail.com")
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.ApprovalStatus = new SelectList(
                      new List<SelectListItem>
                                 {
                                    new SelectListItem { Text = "Approved", Value = "Approved"},
                                    new SelectListItem {  Text = "Not Approved", Value = "Not Approved"},
                                 }, "Value", "Text");

                ViewBag.RegistrationStatus = new SelectList(
                      new List<SelectListItem>
                                 {
                                    new SelectListItem { Text = "Registered", Value = "Registered"},
                                    new SelectListItem {  Text = "Not Registered", Value = "Not Registered"},
                                 }, "Value", "Text");
                

            }
            else if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["AdminDispalayName"]) == "superadmin@gmail.com")
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.ApprovalStatus = new SelectList(
                      new List<SelectListItem>
                                 {
                                    new SelectListItem { Text = "Approved", Value = "Approved"},
                                    new SelectListItem {  Text = "Not Approved", Value = "Not Approved"},
                                 }, "Value", "Text");
                ViewBag.RegistrationStatus = new SelectList(
                      new List<SelectListItem>
                                 {
                                    new SelectListItem { Text = "Registered", Value = "Registered"},
                                    new SelectListItem {  Text = "Not Registered", Value = "Not Registered"},
                                 }, "Value", "Text");

            }
            else
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.ApprovalStatus = new SelectList(
                      new List<SelectListItem>
                                 {
                                    new SelectListItem { Text = "Approved", Value = "Approved"},
                                    new SelectListItem {  Text = "Not Approved", Value = "Not Approved"},
                                 }, "Value", "Text");
                ViewBag.RegistrationStatus = new SelectList(
                      new List<SelectListItem>
                                 {
                                    new SelectListItem { Text = "Registered", Value = "Registered"},
                                    new SelectListItem {  Text = "Not Registered", Value = "Not Registered"},
                                 }, "Value", "Text");

            }
            return View();

        }

        [HttpPost]
        public ActionResult ExEmployeeList(string id, FormCollection frm)
        {
            //4 CSV Report
            string btnSubmit = frm["newButton"].ToString();
            //4 CSV Report

            if (Convert.ToInt32(Session["pk_intAdminId"]) == 0)
            {
                return RedirectToAction("Login");
            }
            if (frm["fk_OfficeMasterId"] != "" && frm["fk_OfficeMasterId"] != null)
            {
                int fk_OfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode", fk_OfficeMasterId);
            }
            else
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
            }

            if (frm["ApprovalStatus"] != "" && frm["ApprovalStatus"] != null)
            {
                string ApprovalStatus = frm["ApprovalStatus"];
                if (ApprovalStatus == "Approved")
                {
                    ViewBag.ApprovalStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Approved", Value = "Approved",Selected=true},
                    new SelectListItem { Text = "Not Approved", Value = "Not Approved"}};
                }
                else
                {
                    ViewBag.ApprovalStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Approved", Value = "Approved"},
                    new SelectListItem { Text = "Not Approved", Value = "Not Approved",Selected=true}};

                }

            }
            else
            {
                ViewBag.ApprovalStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Approved", Value = "Approved"},
                    new SelectListItem { Text = "Not Approved", Value = "Not Approved"}
                };
            }


            if (frm["RegistrationStatus"] != "" && frm["RegistrationStatus"] != null)
            {
                string RegistrationStatus = frm["RegistrationStatus"];
                if (RegistrationStatus == "Registered")
                {
                    ViewBag.RegistrationStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Registered", Value = "Registered",Selected=true},
                    new SelectListItem { Text = "Not Registered", Value = "Not Registered"}};
                }
                else
                {
                    ViewBag.RegistrationStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Registered", Value = "Registered"},
                    new SelectListItem { Text = "Not Registered", Value = "Not Registered",Selected=true}};

                }

            }
            else
            {
                ViewBag.RegistrationStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Registered", Value = "Registered"},
                    new SelectListItem { Text = "Not Registered", Value = "Not Registered"}
                };
            }


            Session["fk_OfficeMasterId"] = null;
            Session["ApprovalStatus"] = null;
            Session["RegistrationStatus"] = null;
           

            Session["fk_OfficeMasterId"] = frm["fk_OfficeMasterId"];
            Session["ApprovalStatus"] = frm["ApprovalStatus"];
            Session["RegistrationStatus"] = frm["RegistrationStatus"];


            //4 CSV Report
            if (btnSubmit == "Export To Excel Report")
            {
                var v = obj.VW_ExEmployeeBeneficiaryAllSSG.Where(x => x.IsActive == true).ToList();



                var sb = new StringBuilder();

                sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14}",
                 "", "", "", "", "", "", "", "", "", "", "", "", "", "", Environment.NewLine);

                //sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15}",
                // "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", Environment.NewLine);

                sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}",
                   "", "", "", "", "", "ExEmployee List Report", "", "", "", "", "", Environment.NewLine);

                sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14}",
                 "", "", "", "", "", "", "", "", "", "", "", "", "", "", Environment.NewLine);

               // sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15}",
                // "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", Environment.NewLine);

                sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14}",
                //sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15}",
                    //"Sl. No.", "Ex-Employee Code", "Office Code", "Beneficiary Name ", "Beneficiary Grade", "Retirement Date", "Email", "Mobile", "Beneficiary Gender", "Age as On Date", "Date of Birth", "Beneficiary Age", "Beneficiary Age Band", "Beneficiary Relation", "Approval Status", Environment.NewLine);
                     "Sl. No.", "Ex-Employee Code", "Office Code", "Beneficiary Name ", "Beneficiary Grade", "Email", "Mobile", "Beneficiary Gender", "Age as On Date", "Date of Birth", "Beneficiary Age", "Beneficiary Age Band", "Beneficiary Relation", "Approval Status", Environment.NewLine);
                //4 Sl. No
                int slNo = 1;
                //4 Sl. No
                foreach (var record in v)
                {


                    sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14}",
                    //sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15}",
                     Convert.IsDBNull(slNo) == true ? "" : "\"" + Convert.ToString(slNo) + "\"",
                        //4 Sl. No
                    Convert.IsDBNull(record.strEmployeeCode) == true ? "" : "\"" + record.strEmployeeCode + "\"",
                    Convert.IsDBNull(record.strOfficeCode) == true ? "" : "\"" + record.strOfficeCode + "\"",
                    Convert.IsDBNull(record.strBeneficiaryName) == true ? "" : "\"" + record.strBeneficiaryName + "\"",
                    Convert.IsDBNull(record.strExEmployeeGrade) == true ? "" : "\"" + record.strExEmployeeGrade + "\"",
                    //Convert.IsDBNull(record.dtRetirementDate) == true ? "" : "\"" + record.dtRetirementDate.Value.ToShortDateString().Replace("null", "") + "\"",
                    Convert.IsDBNull(record.strEmail) == true ? "" : "\"" + record.strEmail + "\"",
                    Convert.IsDBNull(record.strMobile) == true ? "" : "\"" + record.strMobile + "\"",
                    Convert.IsDBNull(record.strSex) == true ? "" : "\"" + record.strSex + "\"",
                    Convert.IsDBNull(record.dtAsOnDate) == true ? "" : "\"" + record.dtAsOnDate.Value.ToShortDateString() + "\"",
                    Convert.IsDBNull(record.dtDOB) == true ? "" : "\"" + record.dtDOB.Value.ToShortDateString() + "\"",
                    Convert.IsDBNull(record.intAge) == true ? "" : "\"" + record.intAge + "\"",
                    Convert.IsDBNull(record.strAgeBand) == true ? "" : "\"" + record.strAgeBand + "\"",
                    Convert.IsDBNull(record.strRelation) == true ? "" : "\"" + record.strRelation + "\"",
                    Convert.IsDBNull(record.IsAdminApproved) == true ? "" : "\"" + record.IsAdminApproved + "\"",
                    Environment.NewLine);
                    //4 Sl. No
                    slNo++;
                    //4 Sl. No
                }

                //Get Current Response  
                var response = System.Web.HttpContext.Current.Response;
                response.BufferOutput = true;
                response.Clear();
                response.ClearHeaders();
                response.ContentEncoding = Encoding.Unicode;
                Response.HeaderEncoding = Encoding.UTF8;
                //Response.BinaryWrite(Encoding.Unicode.GetPreamble());
                response.AddHeader("content-disposition", "attachment;filename=ExEmployeeListReport.CSV ");
                //response.ContentType = "text/plain";
                Response.ContentType = "application/csv";
                response.Write(sb.ToString());
                response.End();

            }
            //4 CSV Report
            
            return View();
        }

        public ActionResult LoadExEmployeeList()
        {
            string fk_OfficeMasterId = "";
            if (Session["intOfficeMasterIdLogin"] != null)
            {
                fk_OfficeMasterId = Session["intOfficeMasterIdLogin"].ToString();
            }
            else
            {
                fk_OfficeMasterId = Session["fk_OfficeMasterId"] == null ? "" : Session["fk_OfficeMasterId"].ToString();
            }

            //Mohua
            string ApprovalStatus = Session["ApprovalStatus"] == null ? "" : Session["ApprovalStatus"].ToString();
            string RegistrationStatus = Session["RegistrationStatus"] == null ? "" : Session["RegistrationStatus"].ToString();

            
            //string dtFromDate = Session["dtFromDate"] == null ? "" : Session["dtFromDate"].ToString();
            //string dtToDate = Session["dtToDate"] == null ? "" : Convert.ToString(Session["dtToDate"]);
            string strStatus = Session["strStatus"] == null ? "" : Session["strStatus"].ToString();

            var draw = Request.Form.GetValues("draw").FirstOrDefault();
            var start = Request.Form.GetValues("start").FirstOrDefault();
            var length = Request.Form.GetValues("length").FirstOrDefault();


            var sortColumn = Request.Form.GetValues("columns[" + Request.Form.GetValues("order[0][column]").FirstOrDefault() + "][name]").FirstOrDefault();
            var sortColumnDir = Request.Form.GetValues("order[0][dir]").FirstOrDefault();


            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;
            //var v = obj.VW_ExEmployeeBeneficiaryAllSSG.ToList();
            var v = obj.VW_ExEmployeeBeneficiaryAll.ToList();
            if (Session["intOfficeMasterIdLogin"] != null && Convert.ToInt32(Session["intOfficeMasterIdLogin"]) != 0)
            {
               int  intfkOfficeId = Convert.ToInt32(Session["intOfficeMasterIdLogin"]);
                // v = obj.VW_ExEmployeeBeneficiaryAllSSG.Where(x =>  x.fk_OfficeMasterId== intfkOfficeId).ToList();
                v = obj.VW_ExEmployeeBeneficiaryAll.Where(x => x.fk_OfficeMasterId == intfkOfficeId).ToList();
            }
            

            if (!string.IsNullOrEmpty(fk_OfficeMasterId))
            {
                int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                v = v.Where(x => x.fk_OfficeMasterId == OfficeMasterID).ToList();
            }
            if (!string.IsNullOrEmpty(ApprovalStatus))
            {
                //int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                if (ApprovalStatus == "Approved")
                {
                    v = v.Where(x => x.IsAdminApproved == true).ToList();
                }
                else
                {
                    v = v.Where(x => x.IsAdminApproved != true).ToList();
                }
            }
            if (!string.IsNullOrEmpty(RegistrationStatus))
            {
                //int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                if (RegistrationStatus == "Registered")
                {
                    v = v.Where(x => x.dtEntryDate != null).ToList();
                    //v = v.Where(x => x.strOfficeCode !=null).ToList();
                }
                else
                {
                    // v = v.Where(x => x.strOfficeCode == null).ToList();
                    v = v.Where(x => x.dtEntryDate == null).ToList();
                }
            }


            //if (!string.IsNullOrEmpty(dtFromDate) && !string.IsNullOrEmpty(dtToDate))
            //{
            //    DateTime fromdate = Convert.ToDateTime(dtFromDate);
            //    DateTime todate = Convert.ToDateTime(dtToDate);
            //    v = v.Where(x => x.dtEntryDate >= fromdate && x.dtEntryDate <= todate).ToList();
            //}
            //else if (!string.IsNullOrEmpty(dtFromDate))
            //{
            //    DateTime fromdate = Convert.ToDateTime(dtFromDate);
            //    v = v.Where(x => x.dtEntryDate >= fromdate && x.dtEntryDate <= DateTime.Today).ToList();
            //}
            //else if (!string.IsNullOrEmpty(dtToDate))
            //{
            //    DateTime todate = Convert.ToDateTime(dtToDate);
            //    v = v.Where(x => x.dtEntryDate <= todate).ToList();
            //}
            string search = Request.Form.GetValues("search[value]").FirstOrDefault();
            if (!(string.IsNullOrEmpty(search)))
            {

                v = v.Where(p =>

                
                SafeToLower(p.strEmployeeCode).Contains(search.ToLower()) ||
                SafeToLower(p.strExEmployeeGrade).Contains(search.ToLower()) ||
                SafeToLower(p.strOfficeCode).Contains(search.ToLower()) ||
                SafeToLower(p.strBeneficiaryName).Contains(search.ToLower()) ||
                SafeToLower(p.strAgeBand).Contains(search.ToLower()) ||
                SafeToLower(p.strRelation).Contains(search.ToLower()) ||
                SafeToLower(p.strSex).Contains(search.ToLower()) ||                
                SafeToLower(p.intAge.ToString()).Contains(search.ToLower()) ||
                SafeToLower(p.strEmail).Contains(search.ToLower()) ||
                SafeToLower(p.strMobile).Contains(search.ToLower()) 
                ).ToList();
            }
            recordsTotal = v.Count();

            //SORT
            if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDir)))
            {

                if (sortColumnDir == "desc")
                {

                    if (sortColumn == "strEmployeeCode")
                    {
                        v = v.OrderByDescending(x => x.strEmployeeCode).ToList();
                    }
                    if (sortColumn == "strBeneficiaryName")
                    {
                        v = v.OrderByDescending(x => x.strBeneficiaryName).ToList();

                    }
                    if (sortColumn == "strExEmployeeGrade")
                    {
                        v = v.OrderByDescending(x => x.strExEmployeeGrade).ToList();
                    }
                    if (sortColumn == "strMobile")
                    {
                        v = v.OrderByDescending(x => x.strMobile).ToList();
                    }

                    if (sortColumn == "intAge")
                    {
                        v = v.OrderByDescending(x => x.intAge).ToList();
                    }
                    if (sortColumn == "strAgeBand")
                    {
                        v = v.OrderByDescending(x => x.strAgeBand).ToList();
                    }

                }

                if (sortColumnDir == "asc")
                {

                    if (sortColumn == "strEmployeeCode")
                    {
                        v = v.OrderBy(x => x.strEmployeeCode).ToList();
                    }
                    if (sortColumn == "strBeneficiaryName")
                    {
                        v = v.OrderBy(x => x.strBeneficiaryName).ToList();

                    }
                    if (sortColumn == "strExEmployeeGrade")
                    {
                        v = v.OrderBy(x => x.strExEmployeeGrade).ToList();
                    }
                    if (sortColumn == "strMobile")
                    {
                        v = v.OrderBy(x => x.strMobile).ToList();
                    }

                    if (sortColumn == "intAge")
                    {
                        v = v.OrderBy(x => x.intAge).ToList();
                    }
                    if (sortColumn == "strAgeBand")
                    {
                        v = v.OrderBy(x => x.strAgeBand).ToList();
                    }
                }

            }

            var data = v.Skip(skip).Take(pageSize).ToList();
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region New ExEmployee Registration

        public ActionResult ExEmployeeRegistrationNew()
        {
            string fk_OfficeMasterId ;
            if (Session["intOfficeMasterIdLogin"] != null)
            {
                fk_OfficeMasterId = Session["intOfficeMasterIdLogin"].ToString();
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.ToList(), "pk_intOfficeId", "strOfficeCode", fk_OfficeMasterId);
            }
            else
            {               
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.ToList(), "pk_intOfficeId", "strOfficeCode");
            }
            ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade");
            ViewBag.dtAsOnDate = obj.tbl_mstExEmployee_Beneficiary.FirstOrDefault().dtAsOnDate.Value.ToShortDateString(); ;
            // ViewBag.fk_intAgeBand = new SelectList(obj.tbl_mstAgeBand.ToList(), "pk_AgeBand", "strAgeBand");
            // ViewBag.fk_intAgeBand_Spouse = new SelectList(obj.tbl_mstAgeBand.ToList(), "pk_AgeBand", "strAgeBand");

            return View();

        }
        [HttpPost]
        public ActionResult ExEmployeeRegistrationNew(FormCollection frm)
        {
            string fk_OfficeMasterId;
            if (Session["intOfficeMasterIdLogin"] != null)
            {
                fk_OfficeMasterId = Session["intOfficeMasterIdLogin"].ToString();
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x=>x.IsActive==true).ToList(), "pk_intOfficeId", "strOfficeCode", fk_OfficeMasterId);
            }
            else
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode", frm["fk_OfficeMasterId"]);
            }
            ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade", frm["fk_intEmpGradeId"]);
            ViewBag.dtAsOnDate = obj.tbl_mstExEmployee_Beneficiary.FirstOrDefault().dtAsOnDate.Value.ToShortDateString(); 
            // ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.ToList(), "pk_intOfficeId", "strOfficeCode", frm["fk_OfficeMasterId"]);
            //ViewBag.fk_intAgeBand = new SelectList(obj.tbl_mstAgeBand.ToList(), "pk_AgeBand", "strAgeBand", frm["fk_intAgeBand"]);
            //ViewBag.fk_intAgeBand_Spouse = new SelectList(obj.tbl_mstAgeBand.ToList(), "pk_AgeBand", "strAgeBand", frm["fk_intAgeBand_Spouse"]);
            var objEmpBeneficiaryMaster = new tbl_mstExEmployee_Beneficiary();

            string EmpCode = frm["strEmployeeCode"];
            int CheckDuplicate = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == EmpCode).Count();
            if (CheckDuplicate == 0)
                 {
                objEmpBeneficiaryMaster.strEmployeeCode = EmpCode;
                objEmpBeneficiaryMaster.fk_OfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                objEmpBeneficiaryMaster.strBeneficiaryName = frm["strBeneficiaryName"];
                objEmpBeneficiaryMaster.strRelation = frm["strRelation"];
                objEmpBeneficiaryMaster.strSex = frm["strSex"];
                objEmpBeneficiaryMaster.dtDOB = Convert.ToDateTime(frm["dtDOB"]);
                objEmpBeneficiaryMaster.dtRetirementDate = Convert.ToDateTime(frm["dtRetirementDate"]);
                objEmpBeneficiaryMaster.intAge = Convert.ToInt32(frm["intAge"]);
                //objEmpBeneficiaryMaster.dtAsOnDate = Convert.ToDateTime(frm["dtAsOnDate"]);
                objEmpBeneficiaryMaster.dtAsOnDate = Convert.ToDateTime(ViewBag.dtAsOnDate);

                int SelfAge = Convert.ToInt32(frm["intAge"]);
                int fk_intAgeBand = obj.tbl_mstAgeBand.ToList().Where(x => x.intLowerAge <= SelfAge && x.intUpperAge >= SelfAge).FirstOrDefault().pk_AgeBand;
                int InsuranceIdEmp = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == fk_intAgeBand).FirstOrDefault().pk_intInsuranceId;
                objEmpBeneficiaryMaster.fk_intAgeBand = fk_intAgeBand;
                objEmpBeneficiaryMaster.fk_InsuranceSlabId = InsuranceIdEmp;
                objEmpBeneficiaryMaster.strEmail = frm["strEmail"];
                objEmpBeneficiaryMaster.strMobile = frm["strMobile"];
                objEmpBeneficiaryMaster.fk_intEmpGradeId = Convert.ToInt32(frm["fk_intEmpGradeId"]);

                int fkId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                objEmpBeneficiaryMaster.strExEmployeeGrade = obj.tbl_mstExEmployeeGrade.Where(x => x.pk_intEmpGradeId == fkId).FirstOrDefault().strGrade;

                objEmpBeneficiaryMaster.strExEmployeeOld_NewStatus = "New";
                objEmpBeneficiaryMaster.IsActive = true;
                objEmpBeneficiaryMaster.dtEntryDate = current;
                obj.tbl_mstExEmployee_Beneficiary.Add(objEmpBeneficiaryMaster);
                obj.SaveChanges();


                if(frm["strRelation_Spouse"]!="")
                { 
                objEmpBeneficiaryMaster.strEmployeeCode = EmpCode;
                objEmpBeneficiaryMaster.fk_OfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                objEmpBeneficiaryMaster.strBeneficiaryName = frm["strBeneficiaryName_Spouse"];

                objEmpBeneficiaryMaster.strRelation = frm["strRelation_Spouse"];
                objEmpBeneficiaryMaster.strSex = frm["strSex_Spouse"];
                objEmpBeneficiaryMaster.dtDOB = Convert.ToDateTime(frm["dtDOB_Spouse"]);
                objEmpBeneficiaryMaster.intAge = Convert.ToInt32(frm["intAge_Spouse"]);
                //objEmpBeneficiaryMaster.dtAsOnDate = Convert.ToDateTime(frm["dtAsOnDate_Spouse"]);
                objEmpBeneficiaryMaster.dtAsOnDate = Convert.ToDateTime(ViewBag.dtAsOnDate);
                objEmpBeneficiaryMaster.fk_intAgeBand = Convert.ToInt32(frm["fk_intAgeBand_Spouse"]);
                int SpouseAge = Convert.ToInt32(frm["intAge_Spouse"]);
                int fk_intAgeBand_Spouse = obj.tbl_mstAgeBand.ToList().Where(x => x.intLowerAge <= SpouseAge && x.intUpperAge >= SpouseAge).FirstOrDefault().pk_AgeBand;
                int InsuranceIdSp = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == fk_intAgeBand_Spouse).FirstOrDefault().pk_intInsuranceId;
                objEmpBeneficiaryMaster.fk_intAgeBand = fk_intAgeBand_Spouse;
                objEmpBeneficiaryMaster.fk_InsuranceSlabId = InsuranceIdSp;
                objEmpBeneficiaryMaster.strEmail = frm["strEmail_Spouse"];
                objEmpBeneficiaryMaster.strMobile = frm["strMobile_Spouse"];
                objEmpBeneficiaryMaster.strExEmployeeGrade = obj.tbl_mstExEmployeeGrade.Where(x => x.pk_intEmpGradeId == fkId).FirstOrDefault().strGrade;
                
                objEmpBeneficiaryMaster.IsActive = true;
                objEmpBeneficiaryMaster.dtEntryDate = current;
                obj.tbl_mstExEmployee_Beneficiary.Add(objEmpBeneficiaryMaster);
                obj.SaveChanges();
                }
                // ViewBag.Message = "Please Complete the Registration Process";
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.Message = "Employee Code Already Exists";
                return RedirectToAction("ExEmployeeRegistrationNew");
            }
            //Utility.SendEmail(tbl_mstExEmployeeProfileDetails.strEmail, "Email Verification", " Email Verification Number is : " + tbl_mstExEmployeeProfileDetails.strEmailOTP);
            //return RedirectToAction("Verification/" + tbl_mstExEmployeeProfileDetails.pk_intEmployeeId);            

        }

        #endregion

        #region Edit ExEmp Details
        public ActionResult ExEmployeeRegistration(int id)
        {
            if (Convert.ToInt32(Session["pk_intAdminId"]) == 0)
            {
                return RedirectToAction("Login");
            }
            ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x=>x.IsActive==true).ToList(), "pk_intOfficeId", "strOfficeCode");
            ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade");
            
            ViewBag.strPremiumStatus = new SelectList(new[]
                {
                  new SelectListItem{Text ="Both Self and Spouse" ,Value ="Both Self and Spouse"},
                  new SelectListItem{Text ="Single Premium( Self Only)" ,Value ="Single Premium( Self Only)"},
                  new SelectListItem{Text ="Single Premium( Spouse Only)" ,Value ="Single Premium( Spouse Only)"}
                  }, "Value", "Text");

            ViewBag.intYearOfRetirement = new SelectList(Enumerable.Range(DateTime.Today.Year-20 , 21).Select(x =>
           new SelectListItem()
           {
               Text = x.ToString(),
               Value = x.ToString()
           }), "Value", "Text");

            ViewBag.intYearOfSeparation = new SelectList(Enumerable.Range(DateTime.Today.Year-40 , 41).Select(x =>
           new SelectListItem()
           {
               Text = x.ToString(),
               Value = x.ToString()
           }), "Value", "Text");                      

            tbl_mstExEmployeeProfileDetails objProfileDetails = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.pk_intEmployeeId == id).FirstOrDefault();
                //ExEmployee
                
                ViewBag.RegDate = objProfileDetails.dtEntryDate.Value.ToShortDateString();
                ViewBag.strEmployeeCode = objProfileDetails.strEmployeeCode;
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.ToList(), "pk_intOfficeId", "strOfficeCode", objProfileDetails.fk_intOfficeMasterId);
            ViewBag.strPremiumStatus = new SelectList(new[]
             {
                  new SelectListItem{Text ="Both Self and Spouse" ,Value ="Both Self and Spouse"},
                  new SelectListItem{Text ="Single Premium( Self Only)" ,Value ="Single Premium( Self Only)"},
                  new SelectListItem{Text ="Single Premium( Spouse Only)" ,Value ="Single Premium( Spouse Only)"}
                  }, "Value", "Text", objProfileDetails.strPremiumStatus);
            if (objProfileDetails.intYearOfRetirement!= null && objProfileDetails.intYearOfRetirement !=0 )
            { 
               ViewBag.intYearOfRetirement = new SelectList(Enumerable.Range(DateTime.Today.Year-20 , 22).Select(x =>
               new SelectListItem()
                {
                    Text = x.ToString(),
                    Value = x.ToString()
                }), "Value", "Text", objProfileDetails.intYearOfRetirement);
            }
           
            if (objProfileDetails.intYearOfSeparation!= null && objProfileDetails.intYearOfSeparation != 0)
            {
                ViewBag.intYearOfRetirement = new SelectList(Enumerable.Range(DateTime.Today.Year-40, 41).Select(x =>

           new SelectListItem()
           {
               Text = x.ToString(),
               Value = x.ToString()
           }), "Value", "Text", objProfileDetails.intYearOfSeparation);
            }

            //Employee
            
                var objEmpBeneficiaryMaster = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.pk_intExEmployeeId == objProfileDetails.fk_intEmpBeneficiaryId).FirstOrDefault();
            // ViewBag.OfficeCode = objOfficeMaster.strOfficeCode;
            if (objEmpBeneficiaryMaster != null)
            {
                ViewBag.strBeneficiaryName = objEmpBeneficiaryMaster.strBeneficiaryName;
                ViewBag.strLastDesignation = objEmpBeneficiaryMaster.strLastDesignation;
                ViewBag.strRelation = objEmpBeneficiaryMaster.strRelation;
                ViewBag.strSex = objEmpBeneficiaryMaster.strSex;
                ViewBag.dtDOB = objEmpBeneficiaryMaster.dtDOB.ToShortDateString();
                ViewBag.dtRetirementDate = objEmpBeneficiaryMaster.dtRetirementDate;
                ViewBag.intAge = Convert.ToString(objEmpBeneficiaryMaster.intAge);
                ViewBag.dtAsOnDate = objEmpBeneficiaryMaster.dtAsOnDate.Value.ToShortDateString();
                var objfk_AgeBand = obj.tbl_mstAgeBand.Where(x => x.pk_AgeBand == objEmpBeneficiaryMaster.fk_intAgeBand).FirstOrDefault();
                ViewBag.strAgeBand_Self = objfk_AgeBand.strAgeBand;
                string EmailEmp = objEmpBeneficiaryMaster.strEmail.Split(',')[0];
                ViewBag.strEmail = EmailEmp;
                ViewBag.strMobile = objEmpBeneficiaryMaster.strMobile;
                ViewBag.strLastDesignation = objEmpBeneficiaryMaster.strLastDesignation;
                ViewBag.IsActiveEmp= objEmpBeneficiaryMaster.IsActive;
                if (objEmpBeneficiaryMaster.fk_intEmpGradeId != null && objEmpBeneficiaryMaster.fk_intEmpGradeId != 0)
                {
                    ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade", objEmpBeneficiaryMaster.fk_intEmpGradeId);
                }
            }                                

                //Spouse
                var objSpBeneficiaryMaster = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.pk_intExEmployeeId == objProfileDetails.fk_intSpBeneficiaryId).FirstOrDefault();
               if(objSpBeneficiaryMaster!=null)
               { 
                ViewBag.strBeneficiaryName_Spouse = objSpBeneficiaryMaster.strBeneficiaryName;
                ViewBag.strRelation_Spouse = objSpBeneficiaryMaster.strRelation;
                ViewBag.strSex_Spouse = objSpBeneficiaryMaster.strSex;
                ViewBag.dtDOB_Spouse = objSpBeneficiaryMaster.dtDOB.ToShortDateString();
                ViewBag.intAge_Spouse = Convert.ToString(objSpBeneficiaryMaster.intAge);
                ViewBag.dtAsOnDate_Spouse = objSpBeneficiaryMaster.dtAsOnDate.Value.ToShortDateString();
                var objfk_AgeBandSp = obj.tbl_mstAgeBand.Where(x => x.pk_AgeBand == objSpBeneficiaryMaster.fk_intAgeBand).FirstOrDefault();
                ViewBag.strAgeBand_Spouse = objfk_AgeBandSp.strAgeBand;
                string EmailSp = objSpBeneficiaryMaster.strEmail.Split(',')[0];
                ViewBag.strEmail_Spouse = EmailSp;
                ViewBag.strMobile_Spouse = objSpBeneficiaryMaster.strMobile;
                ViewBag.strLastDesignation = objSpBeneficiaryMaster.strLastDesignation;
                ViewBag.IsActiveSp = objSpBeneficiaryMaster.IsActive;
                if (objSpBeneficiaryMaster.fk_intEmpGradeId != null)
                {
                    ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade", objSpBeneficiaryMaster.fk_intEmpGradeId);
                }
            }
            

            if (objProfileDetails.fk_intSpBeneficiaryId!=0)
               {
                ViewBag.strFileUploadDeathCertificateofSpouse = objProfileDetails.strFileUploadDeathCertificateofSpouse;
                ViewBag.strFileUploadAadharNoBeneficiary = objProfileDetails.strFileUploadAadharNoBeneficiary;
                ViewBag.strFileUploadPANNoBeneficiary = objProfileDetails.strFileUploadPANNoBeneficiary;
                ViewBag.strFileUploadImageBeneficiary = objProfileDetails.strFileUploadImageBeneficiary;

               }
                ViewBag.strFileUploadservicecertificate = objProfileDetails.strFileUploadservicecertificate;
                ViewBag.strFileUploadLifeCertificate = objProfileDetails.strFileUploadLifeCertificate;
                ViewBag.strFileUploadLifeCertificateBeneficiary = objProfileDetails.strFileUploadLifeCertificateBeneficiary;
                ViewBag.strFileUploadDeathCertificateofEmployee = objProfileDetails.strFileUploadDeathCertificateofEmployee;
                
                ViewBag.strFileUploadAadharNoEmployee = objProfileDetails.strFileUploadAadharNoEmployee;
                
                ViewBag.strFileUploadImageEmployee = objProfileDetails.strFileUploadImageEmployee;
               
                ViewBag.strFileUploadCancelledCheque = objProfileDetails.strFileUploadCancelledCheque;
                ViewBag.strFileUploadECSMandate = objProfileDetails.strFileUploadECSMandate;
                ViewBag.strFileUploadPANNoEmployee = objProfileDetails.strFileUploadPANNoEmployee;
                
                return View(objProfileDetails);
           
        }

        [HttpPost]
        public ActionResult ExEmployeeRegistration(int id,tbl_mstExEmployeeProfileDetails tbl_mstExEmployeeProfileDetails, 
            FormCollection frm, HttpPostedFileBase strFileUploadservicecertificate, HttpPostedFileBase strFileUploadLifeCertificate,
            HttpPostedFileBase strFileUploadLifeCertificateBeneficiary,HttpPostedFileBase strFileUploadDeathCertificateofEmployee, 
            HttpPostedFileBase strFileUploadDeathCertificateofSpouse, HttpPostedFileBase strFileUploadPANNoEmployee, 
            HttpPostedFileBase strFileUploadPANNoBeneficiary, HttpPostedFileBase strFileUploadAadharNoEmployee, 
            HttpPostedFileBase strFileUploadAadharNoBeneficiary, HttpPostedFileBase strFileUploadImageEmployee,
            HttpPostedFileBase strFileUploadImageBeneficiary, HttpPostedFileBase strFileUploadCancelledCheque, 
            HttpPostedFileBase strFileUploadECSMandate)
        {


            string EmpCode = frm["strEmployeeCode"];
            

            

            ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.ToList(), "pk_intOfficeId", "strOfficeCode", frm["fk_OfficeMasterId"]);
            ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade", frm["pk_intEmpGradeId"]);
            ViewBag.strPremiumStatus = new SelectList(new[]
            {
                  new SelectListItem{Text ="Both Self and Spouse" ,Value ="Both Self and Spouse"},
                  new SelectListItem{Text ="Single Premium( Self Only)" ,Value ="Single Premium( Self Only)"},
                  new SelectListItem{Text ="Single Premium( Spouse Only)" ,Value ="Single Premium( Spouse Only)"}
                  }, "Value", "Text", frm["strPremiumStatus"]);
            ViewBag.intYearOfRetirement = new SelectList(Enumerable.Range(DateTime.Today.Year - 20, 21).Select(x =>
            new SelectListItem()
                    {
                        Text = x.ToString(),
                        Value = x.ToString()
                    }), "Value", "Text");

            ViewBag.intYearOfSeparation = new SelectList(Enumerable.Range(DateTime.Today.Year - 40, 41).Select(x =>
            new SelectListItem()
                    {
                        Text = x.ToString(),
                        Value = x.ToString()
                    }), "Value", "Text");

            if (frm["intYearOfRetirement"] != "" && frm["intYearOfRetirement"] != null)
            {
                ViewBag.intYearOfRetirement = new SelectList(Enumerable.Range(DateTime.Today.Year-20, 21).Select(x =>
                new SelectListItem()
                {
                    Text = x.ToString(),
                    Value = x.ToString()
                }), "Value", "Text", frm["intYearOfRetirement"]);
            }
         
            if (frm["intYearOfSeparation"] != "" && frm["intYearOfSeparation"] != null)
            {
                ViewBag.intYearOfSeparation = new SelectList(Enumerable.Range(DateTime.Today.Year-40, 41).Select(x =>
                 new SelectListItem()
                   {
                       Text = x.ToString(),
                       Value = x.ToString()
                   }), "Value", "Text", frm["intYearOfSeparation"]);
            }


            if (ModelState.IsValid)
            {
                //Edit
                
                var objEmpMaster = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == EmpCode).ToList();
                int fk_intEmpBeneficiaryId = 0;
                int fk_intSpBeneficiaryId = 0;
                int pkId_Employee;
                if (Convert.ToString(frm["strPremiumStatus"]) == "Both Self and Spouse" || Convert.ToString(frm["strPremiumStatus"]) == "Single Premium( Self Only)")
                {
                    foreach (var objEmp in objEmpMaster.Where(x => x.strRelation == "Self"))
                    {
                        pkId_Employee = objEmp.pk_intExEmployeeId;
                        string EmailEmp = frm["strEmail"].ToString().Split(',')[0];
                        objEmp.strEmail = EmailEmp;
                        objEmp.strBeneficiaryName = frm["strBeneficiaryName"];
                        objEmp.strMobile = frm["strMobile"];
                        string Relation = Convert.ToString(frm["strRelation"]);
                        var EmpAgeBand = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == EmpCode && x.strRelation == Relation).FirstOrDefault().fk_intAgeBand;
                        fk_intEmpBeneficiaryId = objEmp.pk_intExEmployeeId;
                        objEmp.fk_OfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                        objEmp.fk_intEmpGradeId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                        int fkId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                        objEmp.strExEmployeeGrade = obj.tbl_mstExEmployeeGrade.Where(x => x.pk_intEmpGradeId == fkId).FirstOrDefault().strGrade;
                        objEmp.strLastDesignation = frm["strLastDesignation"];

                        objEmp.dtUpdatedate = current;
                        obj.Entry(objEmp).State = EntityState.Modified;
                        obj.SaveChanges();

                    }
                }
                if (Convert.ToString(frm["strPremiumStatus"]) == "Both Self and Spouse" || Convert.ToString(frm["strPremiumStatus"]) == "Single Premium( Spouse Only)")
                {
                    fk_intEmpBeneficiaryId =  objEmpMaster.Where(x => x.strRelation == "Self").FirstOrDefault().pk_intExEmployeeId;

                    foreach (var objEmp in objEmpMaster.Where(x => x.strRelation == "Spouse"))
                    {
                        string EmailSp = frm["strEmail_Spouse"].ToString().Split(',')[0];
                        objEmp.strEmail = EmailSp;
                        ViewBag.strEmail_Spouse = EmailSp;
                        objEmp.strBeneficiaryName = frm["strBeneficiaryName_Spouse"];
                        objEmp.strMobile = frm["strMobile_Spouse"];
                        string RelationSp = Convert.ToString(frm["strRelation_Spouse"]);
                        var EmpAgeBandSp = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == EmpCode && x.strRelation == RelationSp).FirstOrDefault().fk_intAgeBand;
                        fk_intSpBeneficiaryId = objEmp.pk_intExEmployeeId;
                        objEmp.fk_OfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                        objEmp.fk_intEmpGradeId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                        int fkId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                        objEmp.strExEmployeeGrade = obj.tbl_mstExEmployeeGrade.Where(x => x.pk_intEmpGradeId == fkId).FirstOrDefault().strGrade;
                        objEmp.strLastDesignation = frm["strLastDesignation"];
                        objEmp.dtUpdatedate = current;
                        obj.Entry(objEmp).State = EntityState.Modified;
                        obj.SaveChanges();
                    }
                }
                // var objProfile = tbl_mstExEmployeeProfileDetails.pk_intEmployeeId;
                if (strFileUploadservicecertificate != null)
                {
                    var MineTypeforImage = Utility.getMimeFromFile(strFileUploadservicecertificate);

                    if (MineTypeforImage == "YES" && strFileUploadservicecertificate.ContentLength > 0)
                    {
                        var fileExtension = Path.GetExtension(strFileUploadservicecertificate.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension);
                        strFileUploadservicecertificate.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadservicecertificate = "~/UploadFile/" + newpath;
                    }
                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }
                if (strFileUploadLifeCertificate != null)
                {
                    var MineTypeforPdf = Utility.getMimeFromFile(strFileUploadLifeCertificate);

                    if (MineTypeforPdf == "YES")
                    {
                        var fileExtension1 = Path.GetExtension(strFileUploadLifeCertificate.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension1);
                        strFileUploadLifeCertificate.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadLifeCertificate = "~/UploadFile/" + newpath;
                    }

                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }


                if (strFileUploadLifeCertificateBeneficiary != null)
                {
                    var MineTypeforPdf = Utility.getMimeFromFile(strFileUploadLifeCertificateBeneficiary);

                    if (MineTypeforPdf == "YES")
                    {
                        var fileExtension1 = Path.GetExtension(strFileUploadLifeCertificateBeneficiary.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension1);
                        strFileUploadLifeCertificateBeneficiary.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadLifeCertificateBeneficiary = "~/UploadFile/" + newpath;
                    }

                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }

                if (strFileUploadDeathCertificateofEmployee != null)
                {
                    var MineTypeforImage = Utility.getMimeFromFile(strFileUploadDeathCertificateofEmployee);

                    if (MineTypeforImage == "YES")
                    {
                        var fileExtension = Path.GetExtension(strFileUploadDeathCertificateofEmployee.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension);
                        strFileUploadDeathCertificateofEmployee.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadDeathCertificateofEmployee = "~/UploadFile/" + newpath;
                    }
                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }               
                if (strFileUploadDeathCertificateofSpouse != null)
                {
                    var MineTypeforPdf = Utility.getMimeFromFile(strFileUploadDeathCertificateofSpouse);

                    if (MineTypeforPdf == "YES")
                    {
                        var fileExtension1 = Path.GetExtension(strFileUploadDeathCertificateofSpouse.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension1);
                        strFileUploadDeathCertificateofSpouse.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadDeathCertificateofSpouse = "~/UploadFile/" + newpath;
                    }

                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }
                //else
                //{
                //    tbl_mstExEmployeeProfileDetails.IsSpouseExpired = false;
                //}
                if (strFileUploadPANNoEmployee != null)
                {
                    var MineTypeforPdf = Utility.getMimeFromFile(strFileUploadPANNoEmployee);

                    if (MineTypeforPdf == "YES")
                    {
                        var fileExtension1 = Path.GetExtension(strFileUploadPANNoEmployee.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension1);
                        strFileUploadPANNoEmployee.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadPANNoEmployee = "~/UploadFile/" + newpath;
                    }

                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }
                if (strFileUploadPANNoBeneficiary != null)
                {
                    var MineTypeforPdf = Utility.getMimeFromFile(strFileUploadPANNoBeneficiary);

                    if (MineTypeforPdf == "YES")
                    {
                        var fileExtension1 = Path.GetExtension(strFileUploadPANNoBeneficiary.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension1);
                        strFileUploadPANNoBeneficiary.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadPANNoBeneficiary = "~/UploadFile/" + newpath;
                    }

                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }
                if (strFileUploadAadharNoEmployee != null)
                {
                    var MineTypeforImage = Utility.getMimeFromFile(strFileUploadAadharNoEmployee);

                    if (MineTypeforImage == "YES")
                    {
                        var fileExtension = Path.GetExtension(strFileUploadAadharNoEmployee.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension);
                        strFileUploadAadharNoEmployee.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadAadharNoEmployee = "~/UploadFile/" + newpath;
                    }
                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }
                if (strFileUploadAadharNoBeneficiary != null)
                {
                    var MineTypeforPdf = Utility.getMimeFromFile(strFileUploadAadharNoBeneficiary);

                    if (MineTypeforPdf == "YES")
                    {
                        var fileExtension1 = Path.GetExtension(strFileUploadAadharNoBeneficiary.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension1);
                        strFileUploadAadharNoBeneficiary.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadAadharNoBeneficiary = "~/UploadFile/" + newpath;
                    }

                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }
                if (strFileUploadImageEmployee != null)
                {
                    var MineTypeforImage = Utility.getMimeFromFile(strFileUploadImageEmployee);

                    if (MineTypeforImage == "YES")
                    {
                        var fileExtension = Path.GetExtension(strFileUploadImageEmployee.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension);
                        strFileUploadImageEmployee.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadImageEmployee = "~/UploadFile/" + newpath;
                    }
                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }
                if (strFileUploadImageBeneficiary != null)
                {
                    var MineTypeforPdf = Utility.getMimeFromFile(strFileUploadImageBeneficiary);

                    if (MineTypeforPdf == "YES")
                    {
                        var fileExtension1 = Path.GetExtension(strFileUploadImageBeneficiary.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension1);
                        strFileUploadImageBeneficiary.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadImageBeneficiary = "~/UploadFile/" + newpath;
                    }

                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }
                if (strFileUploadCancelledCheque != null)
                {
                    var MineTypeforImage = Utility.getMimeFromFile(strFileUploadCancelledCheque);

                    if (MineTypeforImage == "YES")
                    {
                        var fileExtension = Path.GetExtension(strFileUploadCancelledCheque.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension);
                        strFileUploadCancelledCheque.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadCancelledCheque = "~/UploadFile/" + newpath;
                    }
                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }
                if (strFileUploadECSMandate != null)
                {
                    var MineTypeforPdf = Utility.getMimeFromFile(strFileUploadECSMandate);

                    if (MineTypeforPdf == "YES")
                    {
                        var fileExtension1 = Path.GetExtension(strFileUploadECSMandate.FileName);
                        var guid = Guid.NewGuid().ToString();
                        var path = Path.Combine(Server.MapPath("~/UploadFile/"), guid + fileExtension1);
                        strFileUploadECSMandate.SaveAs(path);
                        string fl = path.Substring(path.LastIndexOf("\\"));
                        string[] split = fl.Split('\\');
                        string newpath = split[1];
                        tbl_mstExEmployeeProfileDetails.strFileUploadECSMandate = "~/UploadFile/" + newpath;
                    }

                    else
                    {
                        ViewBag.Message = "Invalid file extension or size!";
                    }
                }

                if (tbl_mstExEmployeeProfileDetails.intYearOfSeparation == null || tbl_mstExEmployeeProfileDetails.intYearOfSeparation == 0)
                {
                    tbl_mstExEmployeeProfileDetails.IsSeparated = false;
                }
                else
                {
                    tbl_mstExEmployeeProfileDetails.IsSeparated = true;
                }
                if (tbl_mstExEmployeeProfileDetails.strFileUploadDeathCertificateofEmployee != null)
                { tbl_mstExEmployeeProfileDetails.IsEmployeeExpired = true; }
                //else { tbl_mstExEmployeeProfileDetails.IsEmployeeExpired = false; }
                if (tbl_mstExEmployeeProfileDetails.strFileUploadDeathCertificateofSpouse != null)
                { tbl_mstExEmployeeProfileDetails.IsSpouseExpired = true; }
                //{ tbl_mstExEmployeeProfileDetails.IsSpouseExpired = false; }

                
                tbl_mstExEmployeeProfileDetails.fk_intOfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                tbl_mstExEmployeeProfileDetails.strEmployeeName = Convert.ToString(frm["strBeneficiaryName"]);
                tbl_mstExEmployeeProfileDetails.strSpouseName = Convert.ToString(frm["strBeneficiaryName_Spouse"]);
                if(frm["intYearOfRetirement"]!="" && frm["intYearOfRetirement"]!=null)
                { tbl_mstExEmployeeProfileDetails.intYearOfRetirement = Convert.ToInt32(frm["intYearOfRetirement"]); }                

                tbl_mstExEmployeeProfileDetails.fk_intEmpBeneficiaryId = fk_intEmpBeneficiaryId;
                tbl_mstExEmployeeProfileDetails.fk_intSpBeneficiaryId = fk_intSpBeneficiaryId;

                if (tbl_mstExEmployeeProfileDetails.IsEmployeeExpired == true)
                {
                    tbl_mstExEmployeeProfileDetails.IsEmployeeExpired = true;
                }
                else
                {
                    tbl_mstExEmployeeProfileDetails.IsEmployeeExpired = false;
                }
                tbl_mstExEmployeeProfileDetails.dtUpdateDate = current;          

            ViewBag.strFileUploadservicecertificate = tbl_mstExEmployeeProfileDetails.strFileUploadservicecertificate;
            ViewBag.strFileUploadLifeCertificate = tbl_mstExEmployeeProfileDetails.strFileUploadLifeCertificate;
            ViewBag.strFileUploadLifeCertificateBeneficiary = tbl_mstExEmployeeProfileDetails.strFileUploadLifeCertificateBeneficiary;
            ViewBag.strFileUploadDeathCertificateofEmployee = tbl_mstExEmployeeProfileDetails.strFileUploadDeathCertificateofEmployee;
            ViewBag.strFileUploadDeathCertificateofSpouse = tbl_mstExEmployeeProfileDetails.strFileUploadDeathCertificateofSpouse;
            ViewBag.strFileUploadAadharNoEmployee = tbl_mstExEmployeeProfileDetails.strFileUploadAadharNoEmployee;
            ViewBag.strFileUploadAadharNoBeneficiary = tbl_mstExEmployeeProfileDetails.strFileUploadAadharNoBeneficiary;
            ViewBag.strFileUploadImageEmployee = tbl_mstExEmployeeProfileDetails.strFileUploadImageEmployee;
            ViewBag.strFileUploadImageBeneficiary = tbl_mstExEmployeeProfileDetails.strFileUploadImageBeneficiary;
            ViewBag.strFileUploadCancelledCheque = tbl_mstExEmployeeProfileDetails.strFileUploadCancelledCheque;
            ViewBag.strFileUploadECSMandate = tbl_mstExEmployeeProfileDetails.strFileUploadECSMandate;
            ViewBag.strFileUploadPANNoEmployee = tbl_mstExEmployeeProfileDetails.strFileUploadPANNoEmployee;
            ViewBag.strFileUploadPANNoBeneficiary = tbl_mstExEmployeeProfileDetails.strFileUploadPANNoBeneficiary;
            ViewBag.IsAdminApproved = tbl_mstExEmployeeProfileDetails.IsAdminApproved;
            ViewBag.dtPaymentOptDate = tbl_mstExEmployeeProfileDetails.dtPaymentOptDate.Value.ToShortDateString();
                if (tbl_mstExEmployeeProfileDetails.IsAdminApproved==true)
                {
                    tbl_mstExEmployeeProfileDetails.IsAdminApproved = false;
                }
               
                obj.Entry(tbl_mstExEmployeeProfileDetails).State = EntityState.Modified;
                obj.SaveChanges();

                ViewBag.Message = string.Format("Data Saved Successfully");
                
            //return View(tbl_mstExEmployeeProfileDetails);
            return View();

            }
            else
            {
                string Message = string.Join("; ", ModelState.Values
                                             .SelectMany(x => x.Errors)
                                             .Select(x => x.ErrorMessage));
                ViewBag.Message1 = Message;
                return View(tbl_mstExEmployeeProfileDetails);

            }
        }

        #endregion

        #region ExEmployee Info Details
        public ActionResult ExEmployeeInfoDetails(string id, FormCollection frm)
        {
            int OfficeMasterId = Convert.ToInt32(Session["intOfficeMasterIdLogin"]);

            if (Convert.ToInt32(Session["pk_intAdminId"]) == 0)
            {
                return RedirectToAction("Login");
            }
            if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["AdminDispalayName"]) != "superadmin@gmail.com")
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.ApprovalStatus = new SelectList(
                     new List<SelectListItem>
                                {
                                    new SelectListItem { Text = "Approved", Value = "Approved"},
                                    new SelectListItem {  Text = "Not Approved", Value = "Not Approved"},
                                }, "Value", "Text");

            }
            else if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["AdminDispalayName"]) == "superadmin@gmail.com")
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.ApprovalStatus = new SelectList(
                      new List<SelectListItem>
                                 {
                                    new SelectListItem { Text = "Approved", Value = "Approved"},
                                    new SelectListItem {  Text = "Not Approved", Value = "Not Approved"},
                                 }, "Value", "Text");
            }
            else
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.ApprovalStatus = new SelectList(
                      new List<SelectListItem>
                                 {
                                    new SelectListItem { Text = "Approved", Value = "Approved"},
                                    new SelectListItem {  Text = "Not Approved", Value = "Not Approved"},
                                 }, "Value", "Text");
            }
            return View();
        }

        [HttpPost]
        public ActionResult GetDataFromExEmployee(string arrToString)
        {
            if (arrToString != null)
            {
                using (var db = new HCLExEmployeeContext())
                {
                    db.tbl_mstExEmployeeProfileDetails
                      .Where(x => arrToString.Contains(x.strEmployeeCode))
                      .ToList()
                      .ForEach(a => a.IsAdminApproved = true);

                    //db.SaveChanges();
                    //ViewBag.response = "Successs";

                    db.tbl_mstExEmployeeProfileDetails
                      .Where(x => arrToString.Contains(x.strEmployeeCode))
                      .ToList()
                      .ForEach(a => a.dtRegistrationApprovedDate = current);

                    db.tbl_mstExEmployeeProfileDetails
                      .Where(x => arrToString.Contains(x.strEmployeeCode))
                      .ToList()
                      .ForEach(a => a.strEmail = Utility.SendEmail(a.strEmail, "Account Activation", "Dear "+ a.strEmployeeName + "Your Account is Activated"));
                      //.ForEach(a => a.strEmail = Utility.SendEmail("Hclcprmstest@gmail.com", "Account Activation", "Your Account is Activated"));
                    db.SaveChanges();
                    
                    ViewBag.response = "Approved";


                   
                    // Send Email for active status///
                }
            }
            else
            {
                ViewBag.response = string.Format("Select Employee Information Request");
            }
            string message = "Approved";

            return Json(new { message = message, JsonRequestBehavior.AllowGet });

        }
        public ActionResult LoadExEmployeeInfoDetails                                                                                  ()
        {
            string fk_OfficeMasterId = "";
            if (Session["intOfficeMasterIdLogin"] != null)
            {
                fk_OfficeMasterId = Session["intOfficeMasterIdLogin"].ToString();
            }
            else
            {
                fk_OfficeMasterId = Session["fk_OfficeMasterId"] == null ? "" : Session["fk_OfficeMasterId"].ToString();
            }

            //Mohua
            string ApprovalStatus = Session["ApprovalStatus"] == null ? "" : Session["ApprovalStatus"].ToString();
            string dtFromDate = Session["dtFromDate"] == null ? "" : Session["dtFromDate"].ToString();
            string dtToDate = Session["dtToDate"] == null ? "" :Convert.ToString(Session["dtToDate"]);
            string strStatus = Session["strStatus"] == null ? "" : Session["strStatus"].ToString();

            var draw = Request.Form.GetValues("draw").FirstOrDefault();
            var start = Request.Form.GetValues("start").FirstOrDefault();
            var length = Request.Form.GetValues("length").FirstOrDefault();


            var sortColumn = Request.Form.GetValues("columns[" + Request.Form.GetValues("order[0][column]").FirstOrDefault() + "][name]").FirstOrDefault();
            var sortColumnDir = Request.Form.GetValues("order[0][dir]").FirstOrDefault();


            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            //var v = obj.VWExEmployeeProfileDetails.Where(x => x.IsActive == true).OrderBy(x => x.IsAdminApproved).ToList();
            //var v = obj.VWExEmployeeProfileDetails_New.Where(x => x.IsActive == true).OrderBy(x => x.IsAdminApproved).ToList();
            var v = obj.VW_ExEmployeeInformationDetailsSSG.OrderBy(x => x.IsAdminApproved).ToList();
            

            if (!string.IsNullOrEmpty(fk_OfficeMasterId))
            {
                int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                v = v.Where(x => x.fk_intOfficeMasterId == OfficeMasterID).ToList();
            }
            if (!string.IsNullOrEmpty(ApprovalStatus))
            {
                //int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                if (ApprovalStatus == "Approved")
                {
                    v = v.Where(x => x.IsAdminApproved == true).ToList();
                }
                else
                {
                    v = v.Where(x => x.IsAdminApproved != true ).ToList();
                }
            }
            if (!string.IsNullOrEmpty(dtFromDate) && !string.IsNullOrEmpty(dtToDate))
            {
                DateTime fromdate = Convert.ToDateTime(dtFromDate);
                DateTime todate = Convert.ToDateTime(dtToDate);
                v = v.Where(x => x.dtEntryDate >= fromdate && x.dtEntryDate<= todate).ToList();
            }
            else if (!string.IsNullOrEmpty(dtFromDate))
            {
                DateTime fromdate = Convert.ToDateTime(dtFromDate);
                v = v.Where(x => x.dtEntryDate >= fromdate && x.dtEntryDate<= DateTime.Today).ToList();
            }
            else if (!string.IsNullOrEmpty(dtToDate))
            {
                DateTime todate = Convert.ToDateTime(dtToDate);
                v = v.Where(x => x.dtEntryDate <= todate).ToList();
            }
            string search = Request.Form.GetValues("search[value]").FirstOrDefault();
            if (!(string.IsNullOrEmpty(search)))
            {

                v = v.Where(p =>

                //SafeToLower(p.strEmployeeCode).Contains(search.ToLower()) ||
                //SafeToLower(p.strOfficeCode).Contains(search.ToLower()) ||
                //SafeToLower(p.strEmployeeName).Contains(search.ToLower()) ||
                //SafeToLower(p.strExEmployeeGradeEMP).Contains(search.ToLower()) ||
                //SafeToLower(p.strEmailEMP).Contains(search.ToLower()) ||
                //SaggfeToLower(p.strMobileEMP).Contains(search.ToLower())
                //SafeToLower(p.strAgeBandEMP.ToString()).Contains(search.ToLower())

                SafeToLower(p.strEmployeeCode).Contains(search.ToLower()) ||
                SafeToLower(p.strOfficeCode).Contains(search.ToLower()) ||
                SafeToLower(p.strEmployeeName).Contains(search.ToLower()) ||
                //SafeToLower(p.strExEmployeeGradeEMP).Contains(search.ToLower()) ||
                SafeToLower(p.strEmailEMP).Contains(search.ToLower()) ||
                SafeToLower(p.strMobileEMP).Contains(search.ToLower())


                ).ToList();
            }
            recordsTotal = v.Count();

            //SORT
            if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDir)))
            {

                if (sortColumnDir == "desc")
                {

                    if (sortColumn == "strEmployeeCode")
                    {
                        v = v.OrderByDescending(x => x.strEmployeeCode).ToList();
                    }
                    if (sortColumn == "strEmployeeName")
                    {
                        v = v.OrderByDescending(x => x.strEmployeeName).ToList();

                    }
                    if (sortColumn == "strExEmployeeGradeEMP")
                    {
                        v = v.OrderByDescending(x => x.strExEmployeeGradeEMP).ToList();
                    }
                    if (sortColumn == "strMobileEMP")
                    {
                        v = v.OrderByDescending(x => x.strMobileEMP).ToList();
                    }

                    if (sortColumn == "intAgeEMP")
                    {
                        v = v.OrderByDescending(x => x.intAgeEMP).ToList();
                    }
                    if (sortColumn == "strAgeBandEMP")
                    {
                        v = v.OrderByDescending(x => x.strAgeBandEMP).ToList();
                    }

                }

                if (sortColumnDir == "asc")
                {

                    if (sortColumn == "strEmployeeCode")
                    {
                        v = v.OrderBy(x => x.strEmployeeCode).ToList();
                    }
                    if (sortColumn == "strEmployeeName")
                    {
                        v = v.OrderBy(x => x.strEmployeeName).ToList();

                    }
                    if (sortColumn == "strExEmployeeGradeEMP")
                    {
                        v = v.OrderBy(x => x.strExEmployeeGradeEMP).ToList();
                    }
                    if (sortColumn == "strMobileEMP")
                    {
                        v = v.OrderBy(x => x.strMobileEMP).ToList();
                    }

                    if (sortColumn == "intAgeEMP")
                    {
                        v = v.OrderBy(x => x.intAgeEMP).ToList();
                    }
                    if (sortColumn == "strAgeBandEMP")
                    {
                        v = v.OrderBy(x => x.strAgeBandEMP).ToList();
                    }
                }

            }

            var data = v.Skip(skip).Take(pageSize).ToList();
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult ExEmployeeInfoDetails(string id, FormCollection frm, string btnApprove)
        {

            if (Convert.ToInt32(Session["pk_intAdminId"]) == 0)
            {
                return RedirectToAction("Login");
            }
            if (frm["fk_OfficeMasterId"] != "" && frm["fk_OfficeMasterId"] != null)
            {
                int fk_OfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode", fk_OfficeMasterId);
            }
            else
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
            }

            if (frm["ApprovalStatus"] != "" && frm["ApprovalStatus"] != null)
            {
                string ApprovalStatus = frm["ApprovalStatus"];
                if (ApprovalStatus == "Approved")
                {
                    ViewBag.ApprovalStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Approved", Value = "Approved",Selected=true},
                    new SelectListItem { Text = "Not Approved", Value = "Not Approved"}};
                }
                else
                {
                    ViewBag.ApprovalStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Approved", Value = "Approved"},
                    new SelectListItem { Text = "Not Approved", Value = "Not Approved",Selected=true}};

                }

            }
            else
            {
                ViewBag.ApprovalStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Approved", Value = "Approved"},
                    new SelectListItem { Text = "Not Approved", Value = "Not Approved"}
                };
            }
            if (frm["dtFromDate"] != null && frm["dtFromDate"] != "")
            { ViewBag.dtFromDate = frm["dtFromDate"].ToString(); }

            if (frm["dtToDate"] != null && frm["dtToDate"] != "")
            { ViewBag.dtToDate = frm["dtToDate"].ToString(); }

            Session["fk_OfficeMasterId"] = null;
            Session["ApprovalStatus"] = null;
            Session["dtFromDate"] = null;
            Session["dtToDate"] = null;


            Session["fk_OfficeMasterId"] = frm["fk_OfficeMasterId"];
            Session["ApprovalStatus"] = frm["ApprovalStatus"];
            Session["dtFromDate"] = frm["dtFromDate"];
            Session["dtToDate"] = frm["dtToDate"];

           
            string btnSubmit = Convert.ToString(frm["newButton"]);
            if(btnSubmit!= "" && btnSubmit!= null)
            { 
            //4 CSV Report
            if (btnSubmit == "Export To Excel Report")
            {               

                string fk_OfficeMasterId = Session["fk_OfficeMasterId"] == null ? "" : Session["fk_OfficeMasterId"].ToString();
                string ApprovalStatus = Session["ApprovalStatus"] == null ? "" : Session["ApprovalStatus"].ToString();
                string dtFromDate = Session["dtFromDate"] == null ? "" : Session["dtFromDate"].ToString();
                string dtToDate = Session["dtToDate"] == null ? "" : Convert.ToString(Session["dtToDate"]);

                //var v = obj.VWExEmployeeProfileDetails.Where(x => x.IsActive == true).ToList();
                 var v = obj.VW_ExEmployeeInformationDetailsSSG.ToList();

                    if (!string.IsNullOrEmpty(fk_OfficeMasterId))
                {
                    int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                    v = v.Where(x => x.fk_intOfficeMasterId == OfficeMasterID).ToList();
                }
                if (!string.IsNullOrEmpty(ApprovalStatus))
                {
                    //int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                    if (ApprovalStatus == "Approved")
                    {
                        v = v.Where(x => x.IsAdminApproved == true).ToList();
                    }
                    else
                    {
                        v = v.Where(x => x.IsAdminApproved != true).ToList();
                    }
                }
                if (!string.IsNullOrEmpty(dtFromDate) && !string.IsNullOrEmpty(dtToDate))
                {
                    DateTime fromdate = Convert.ToDateTime(dtFromDate);
                    DateTime todate = Convert.ToDateTime(dtToDate);
                    v = v.Where(x => x.dtEntryDate >= fromdate && x.dtEntryDate <= todate).ToList();
                }
                else if (!string.IsNullOrEmpty(dtFromDate))
                {
                    DateTime fromdate = Convert.ToDateTime(dtFromDate);
                    v = v.Where(x => x.dtEntryDate >= fromdate && x.dtEntryDate <= DateTime.Today).ToList();
                }
                else if (!string.IsNullOrEmpty(dtToDate))
                {
                    DateTime todate = Convert.ToDateTime(dtToDate);
                    v = v.Where(x => x.dtEntryDate <= todate).ToList();
                }



                var sb = new StringBuilder();

                sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28}",
                 "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", Environment.NewLine);

                sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19}",
                   "", "", "", "", "", "Ex-Employee Registration Details Report", "", "", "", "", "", "", "", "", "", "", "", "", "", Environment.NewLine);

                sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28}",
                  "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", Environment.NewLine);


                sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28}",
                    "Sl. No.","Ex-Employee Code", "Premium Status", "Office Name", "Ex-Employee Name", "Spouse Name", "Last Office", "Last Designation","Ex-Employee Age", "Spouse Age","Mobile No.","Email", "Ex-Employee's PAN No.", "Spouse's PAN No.", "Ex-Employee's Aadhar No", "Spouse's Aadhar No","Ex-Employee Premium Amount", "Spouse Premium Amount", "Ex-Employee Expired", "Spouse Expired",  "Present Address","Permanent Address", "Account Holder Name", "Bank Name", "Bank Address", "IFSC Code", "Admin Remarks", "Approval Status", Environment.NewLine);
                //4 Sl. No
                int slNo = 1;
                //4 Sl. No
                foreach (var record in v)
                {
                    sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28}",
                     Convert.IsDBNull(slNo) == true ? "" : "\"" + Convert.ToString(slNo) + "\"",
                    //4 Sl. No
                    Convert.IsDBNull(record.strEmployeeCode) == true ? "" : "\"" + record.strEmployeeCode + "\"",
                    Convert.IsDBNull(record.strPremiumStatus) == true ? "" : "\"" + record.strPremiumStatus + "\"",
                    Convert.IsDBNull(record.strOfficeCode) == true ? "" : "\"" + record.strOfficeCode + "\"",
                    //Convert.IsDBNull(record.dtConsultationDate) == true ? "" : "\"" + record.dtConsultationDate.Value.ToShortDateString() + "\"",
                    Convert.IsDBNull(record.strEmployeeName) == true ? "" : "\"" + record.strEmployeeName + "\"",
                    Convert.IsDBNull(record.strSpouseName) == true ? "" : "\"" + record.strSpouseName + "\"",
                    Convert.IsDBNull(record.strLastOffice) == true ? "" : "\"" + record.strLastOffice + "\"",
                    Convert.IsDBNull(record.strLastDesignation) == true ? "" : "\"" + record.strLastDesignation + "\"",
                    Convert.IsDBNull(record.intAgeEMP) == true ? "" : "\"" + record.intAgeEMP + "\"",
                    Convert.IsDBNull(record.intAgeSP) == true ? "" : "\"" + record.intAgeSP + "\"",
                    Convert.IsDBNull(record.strMobileEMP) == true ? "" : "\"" + record.strMobileEMP + "\"",
                    Convert.IsDBNull(record.strEmailEMP) == true ? "" : "\"" + record.strEmailEMP + "\"",
                    Convert.IsDBNull(record.strPANNoEmployee) == true ? "" : "\"" + record.strPANNoEmployee + "\"",
                    Convert.IsDBNull(record.strPANNoBeneficiary) == true ? "" : "\"" + record.strPANNoBeneficiary + "\"",
                    Convert.IsDBNull(record.strAadharNoEmployee) == true ? "" : "\"" + record.strAadharNoEmployee + "\"",
                    Convert.IsDBNull(record.strAadharNoBeneficiary) == true ? "" : "\"" + record.strAadharNoBeneficiary + "\"",
                    Convert.IsDBNull(record.intBeneficiaryFullPremiumEMP) == true ? "" : "\"" + record.intBeneficiaryFullPremiumEMP + "\"",
                    Convert.IsDBNull(record.intBeneficiaryFullPremiumSP) == true ? "" : "\"" + record.intBeneficiaryFullPremiumSP + "\"",
                    Convert.IsDBNull(record.IsEmployeeExpired) == true ? "" : "\"" + record.IsEmployeeExpired + "\"",
                    Convert.IsDBNull(record.IsSpouseExpired) == true ? "" : "\"" + record.IsSpouseExpired + "\"",
                    Convert.IsDBNull(record.strPresentAddress) == true ? "" : "\"" + record.strPresentAddress + "\"",
                    Convert.IsDBNull(record.strPermanentAddress) == true ? "" : "\"" + record.strPermanentAddress + "\"",
                    Convert.IsDBNull(record.strAccountHolderName) == true ? "" : "\"" + record.strAccountHolderName + "\"",
                    Convert.IsDBNull(record.strBankName) == true ? "" : "\"" + record.strBankName + "\"",
                    Convert.IsDBNull(record.strBankBranchAddresswithPIN) == true ? "" : "\"" + record.strBankBranchAddresswithPIN + "\"",
                    Convert.IsDBNull(record.strIFSCCode) == true ? "" : "\"" + record.strIFSCCode + "\"",
                    Convert.IsDBNull(record.strRemarks) == true ? "" : "\"" + record.strRemarks + "\"",
                    Convert.IsDBNull(record.IsAdminApproved) == true ? "" : "\"" + record.IsAdminApproved + "\"",
                    Environment.NewLine);
                    //4 Sl. No
                    slNo++;
                    //4 Sl. No
                }

                //Get Current Response  
                var response = System.Web.HttpContext.Current.Response;
                response.BufferOutput = true;
                response.Clear();
                response.ClearHeaders();
                response.ContentEncoding = Encoding.Unicode;
                Response.HeaderEncoding = Encoding.UTF8;
                //Response.BinaryWrite(Encoding.Unicode.GetPreamble());
                response.AddHeader("content-disposition", "attachment;filename=ExEmployeeInformationDetailsReport.CSV ");
                //response.ContentType = "text/plain";
                Response.ContentType = "application/csv";
                response.Write(sb.ToString());
                response.End();

            }
                //4 CSV Report
            }
            return View();
        }

        public ActionResult EmployeeDetailsbyEmployeeCode(string id)
        {
            var EmployeeProfileDetails = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == id).FirstOrDefault();
            int EmpBeneficiaryId = EmployeeProfileDetails.fk_intEmpBeneficiaryId;
            int SpouseBeneficiaryId = EmployeeProfileDetails.fk_intSpBeneficiaryId;

            ViewBag.ExEmployeeDetails = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.pk_intExEmployeeId == EmpBeneficiaryId).ToList();
            ViewBag.ExSpouseDetails = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.pk_intExEmployeeId == SpouseBeneficiaryId).ToList();

            var ExEmployeeBeneficiaryProfileDetails = obj.VW_ExEmployeeBeneficiary.Where(x => x.strEmployeeCode == id).FirstOrDefault();
            //ViewBag.strExEmployeeGrade = ExEmployeeBeneficiaryProfileDetails.strExEmployeeGrade;
            ViewBag.strEmployeeCode = ExEmployeeBeneficiaryProfileDetails.strEmployeeCode;
            ViewBag.strExEmployeeGrade = ExEmployeeBeneficiaryProfileDetails.strExEmployeeGrade;
            ViewBag.strOfficeCode = ExEmployeeBeneficiaryProfileDetails.strOfficeCode;
            ViewBag.strLastDesignation = ExEmployeeBeneficiaryProfileDetails.strLastDesignation;
            ViewBag.dtPaymentOptDate = ExEmployeeBeneficiaryProfileDetails.dtPaymentOptDate.Value.ToShortDateString();
            ViewBag.strRemarks = EmployeeProfileDetails.strRemarks;
            return View(ExEmployeeBeneficiaryProfileDetails);
        }
        [HttpPost]
        public ActionResult EmployeeDetailsbyEmployeeCode(string id, VW_ExEmployeeBeneficiary VW_ExEmployeeBeneficiary, FormCollection frm, string btnSubmit)
        {
            var EmployeeProfileDetails = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == id).FirstOrDefault();
            int EmpBeneficiaryId = EmployeeProfileDetails.fk_intEmpBeneficiaryId;
            int SpouseBeneficiaryId = EmployeeProfileDetails.fk_intSpBeneficiaryId;

            ViewBag.ExEmployeeDetails = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.pk_intExEmployeeId == EmpBeneficiaryId).ToList();
            ViewBag.ExSpouseDetails = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.pk_intExEmployeeId == SpouseBeneficiaryId).ToList();

            var ExEmployeeBeneficiaryProfileDetails = obj.VW_ExEmployeeBeneficiary.Where(x => x.strEmployeeCode == id).FirstOrDefault();
            ViewBag.strEmployeeCode = ExEmployeeBeneficiaryProfileDetails.strExEmployeeGrade;
            ViewBag.strOfficeCode = ExEmployeeBeneficiaryProfileDetails.strOfficeCode;
            ViewBag.strLastDesignation = ExEmployeeBeneficiaryProfileDetails.strLastDesignation;

            if (btnSubmit == "Approve")
            {
                EmployeeProfileDetails.IsAdminApproved = true;
                EmployeeProfileDetails.dtRegistrationApprovedDate = current;
            }
           
            EmployeeProfileDetails.strRemarks = frm["strRemarks"];
            obj.Entry(EmployeeProfileDetails).State = EntityState.Modified;
            obj.SaveChanges();
            ViewBag.strRemarks = frm["strRemarks"];
            ViewBag.Message = "Ex-Employee Status is Approved";
            return View(VW_ExEmployeeBeneficiary);
        }

        #endregion
        public ActionResult Report()
        {
            return View();
        }

        #region Employee Insurance Details
        public ActionResult ExEmployeeInsuranceDetails(string id, FormCollection frm)
        {
            int OfficeMasterId = Convert.ToInt32(Session["intOfficeMasterIdLogin"]);

            if (Convert.ToInt32(Session["pk_intAdminId"]) == 0)
            {
                return RedirectToAction("Login");
            }
            if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["AdminDispalayName"]) != "superadmin@gmail.com")
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.ApprovalStatus = new SelectList(
                     new List<SelectListItem>
                                {
                                    new SelectListItem { Text = "Approved", Value = "Approved"},
                                    new SelectListItem {  Text = "Not Approved", Value = "Not Approved"},
                                }, "Value", "Text");
                ViewBag.PaymentStatus = new SelectList(
                     new List<SelectListItem>
                                {
                                    new SelectListItem { Text = "Paid", Value = "Paid"},
                                    new SelectListItem {  Text = "Not Paid", Value = "Not Paid"},
                                }, "Value", "Text");

            }
            else if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["AdminDispalayName"]) == "superadmin@gmail.com")
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.ApprovalStatus = new SelectList(
                      new List<SelectListItem>
                                 {
                                    new SelectListItem { Text = "Approved", Value = "Approved"},
                                    new SelectListItem {  Text = "Not Approved", Value = "Not Approved"},
                                 }, "Value", "Text");

                ViewBag.PaymentStatus = new SelectList(
                     new List<SelectListItem>
                                {
                                    new SelectListItem { Text = "Paid", Value = "Paid"},
                                    new SelectListItem {  Text = "Not Paid", Value = "Not Paid"},
                                }, "Value", "Text");
            }
            else
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.ApprovalStatus = new SelectList(
                      new List<SelectListItem>
                                 {
                                    new SelectListItem { Text = "Approved", Value = "Approved"},
                                    new SelectListItem {  Text = "Not Approved", Value = "Not Approved"},
                                 }, "Value", "Text");
                ViewBag.PaymentStatus = new SelectList(
                    new List<SelectListItem>
                               {
                                    new SelectListItem { Text = "Paid", Value = "Paid"},
                                    new SelectListItem {  Text = "Not Paid", Value = "Not Paid"},
                               }, "Value", "Text");
            }
            return View();
        }

        [HttpPost]
        public ActionResult GetDataFromExEmployeeInsurance(string arrToString)
        {
            if (arrToString != null)
            {
                using (var db = new HCLExEmployeeContext())
                {
                    var ids = arrToString.Split(',')
                                  .Select(id =>
                                  {
                                      int result;
                                      return int.TryParse(id, out result) ? (int?)result : null;
                                  })
                                  .Where(id => id.HasValue)
                                  .Select(id => id.Value)
                                  .ToList();

                    var TranDetails = db.tbl_transactions
                      .Where(x => ids.Contains(x.pk_intTransactionsId))
                      .ToList();

                    TranDetails
                      .ForEach(a => a.IsAdminApproved = true);

                    TranDetails
                       .ForEach(a => a.dtAdminApprovedDate = current);


                    db.SaveChanges();


                    foreach (var tran in TranDetails)
                    {
                        //ssg add- email to employee after paymet approval by admin

                        var EmpDetails = db.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == tran.strEmpCode).FirstOrDefault();
                        if (EmpDetails != null)
                        {
                            Utility.SendEmail(EmpDetails.strEmail, "Payment Received", "Dear " + EmpDetails.strEmployeeName + " Your Payment is Received.");
                        }
                        //db.tbl_mstExEmployeeProfileDetails
                        // .Where(x => arrToString.Contains(x.strEmployeeCode))
                        // .ToList()
                        // .ForEach(a => a.strEmail = Utility.SendEmail(a.strEmail, "Payment Received", "Dear " + a.strEmployeeName + "Your Payment is Received."));
                    }
                    //ssg add ends

                    ViewBag.response = "Success";

                   
                }
            }
            else
            {
                ViewBag.response = string.Format("Select Employee Information Request");
            }
            string message = "Success";

            return Json(new { message = message, JsonRequestBehavior.AllowGet });

        }
        public ActionResult LoadExEmployeeInsuranceDetails()
        {
            string fk_OfficeMasterId = "";
            if (Session["intOfficeMasterIdLogin"] != null)
            {
                fk_OfficeMasterId = Session["intOfficeMasterIdLogin"].ToString();
            }
             else
            {
                fk_OfficeMasterId = Session["fk_OfficeMasterId"] == null ? "" : Session["fk_OfficeMasterId"].ToString();
            }

         
            string ApprovalStatus = Session["ApprovalStatus"] == null ? "" : Session["ApprovalStatus"].ToString();
            string PaymentStatus = Session["PaymentStatus"] == null ? "" : Session["PaymentStatus"].ToString();            
            string dtFromDate = Session["dtFromDate"] == null ? "" : Session["dtFromDate"].ToString();
            string dtToDate = Session["dtToDate"] == null ? "" : Convert.ToString(Session["dtToDate"]);
            string strStatus = Session["strStatus"] == null ? "" : Session["strStatus"].ToString();

            var draw = Request.Form.GetValues("draw").FirstOrDefault();
            var start = Request.Form.GetValues("start").FirstOrDefault();
            var length = Request.Form.GetValues("length").FirstOrDefault();


            var sortColumn = Request.Form.GetValues("columns[" + Request.Form.GetValues("order[0][column]").FirstOrDefault() + "][name]").FirstOrDefault();
            var sortColumnDir = Request.Form.GetValues("order[0][dir]").FirstOrDefault();


            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            //var v = obj.VWExEmployeeInsuranceDetails.Where(x => x.IsActive == true ).ToList();
           var v = obj.VW_TransactionInsuranceDetailsNew.Where(x => x.IsAdminApprovedProfileDetails == true).ToList();
           //var v = obj.VWTransactionInsuranceDetails.Where(x => x.IsActive == true).ToList();
            



            if (!string.IsNullOrEmpty(fk_OfficeMasterId))
            {
                int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                v = v.Where(x => x.fk_intOfficeMasterId == OfficeMasterID).ToList();
            }
            if (!string.IsNullOrEmpty(ApprovalStatus))
            {
                //int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                if (ApprovalStatus == "Approved")
                {
                    v = v.Where(x => x.IsAdminApproved == true).ToList();
                }
                else
                {
                    v = v.Where(x => x.IsAdminApproved != true).ToList();
                }
            }
            if (!string.IsNullOrEmpty(PaymentStatus))
            {                
                if (PaymentStatus == "Paid")
                {
                    v = v.Where(x => x.strStatus == "success").ToList();
                }
                else
                {
                    v = v.Where(x => x.strStatus != "success").ToList();
                }
            }
            if (!string.IsNullOrEmpty(dtFromDate) && !string.IsNullOrEmpty(dtToDate))
            {
                DateTime fromdate = Convert.ToDateTime(dtFromDate);
                DateTime todate = Convert.ToDateTime(dtToDate);
                v = v.Where(x => x.dtTransactionsDate >= fromdate && x.dtTransactionsDate <= todate).ToList();
            }
            else if (!string.IsNullOrEmpty(dtFromDate))
            {
                DateTime fromdate = Convert.ToDateTime(dtFromDate);
                v = v.Where(x => x.dtTransactionsDate >= fromdate && x.dtTransactionsDate <= DateTime.Today).ToList();
            }
            else if (!string.IsNullOrEmpty(dtToDate))
            {
                DateTime todate = Convert.ToDateTime(dtToDate);
                v = v.Where(x => x.dtTransactionsDate <= todate).ToList();
            }
            string search = Request.Form.GetValues("search[value]").FirstOrDefault();
            if (!(string.IsNullOrEmpty(search)))
            {

                v = v.Where(p =>

                SafeToLower(p.strEmpCode).Contains(search.ToLower()) ||
                SafeToLower(p.strOfficeCode).Contains(search.ToLower()) ||
                SafeToLower(p.strExEmployeeGradeSP).Contains(search.ToLower()) ||
                SafeToLower(p.strEmployeeName).Contains(search.ToLower()) ||
                SafeToLower(p.strSpouseName).Contains(search.ToLower()) ||
                SafeToLower(p.strSexEMP).Contains(search.ToLower()) ||
                SafeToLower(p.strRelationEMP).Contains(search.ToLower()) ||
                //SafeToLower(Convert.ToString(p.intAgeEMP)).Contains(search.ToLower()) ||
                //SafeToLower(p.strAgeBandEMP).Contains(search.ToLower()) ||

                //SafeToLower(p.strSpouseName).Contains(search.ToLower()) ||
                //SafeToLower(p.strSexSP).Contains(search.ToLower()) ||
                //SafeToLower(p.strRelationSP).Contains(search.ToLower()) ||
                //SafeToLower(Convert.ToString(p.intAgeSP)).Contains(search.ToLower()) ||
                //SafeToLower(p.strAgeBandSP).Contains(search.ToLower()) ||
                //SafeToLower(p.strFinYearEMP).Contains(search.ToLower()) ||
                //SafeToLower(p.strBIDRNameEMP).Contains(search.ToLower()) ||
                //SafeToLower(p.intBeneficiaryFullPremiumEMP.ToString()).Contains(search.ToLower()) ||
                //SafeToLower(p.intBeneficiaryFullPremiumSP.ToString()).Contains(search.ToLower()) ||
                //SafeToLower(p.intPremiumAmountTotal.ToString()).Contains(search.ToLower()) ||

                
               // SafeToLower(p.IsPaid.ToString()).Contains(search.ToLower()) ||
                SafeToLower(p.IsAdminApproved.ToString()).Contains(search.ToLower())
                ).ToList();
            }
            recordsTotal = v.Count();

            //SORT
            if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDir)))
            {

                if (sortColumnDir == "desc")
                {

                    if (sortColumn == "strEmployeeCode")
                    {
                        v = v.OrderByDescending(x => x.strEmpCode).ToList();
                    }
                    //Self
                    if (sortColumn == "strEmployeeName")
                    {
                        v = v.OrderByDescending(x => x.strEmployeeName).ToList();

                    }
                    if (sortColumn == "strExEmployeeGradeEMP")
                    {
                        v = v.OrderByDescending(x => x.strExEmployeeGradeEMP).ToList();
                    }
                    if (sortColumn == "strSexEMP")
                    {
                        v = v.OrderByDescending(x => x.strSexEMP).ToList();
                    }
                    if (sortColumn == "strRelationEMP")
                    {
                        v = v.OrderByDescending(x => x.strRelationEMP).ToList();
                    }
                    //if (sortColumn == "intAgeEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.intAgeEMP).ToList();
                    //}
                    //if (sortColumn == "strAgeBandEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.strAgeBandEMP).ToList();
                    //}
                    ////Spouse
                    //if (sortColumn == "strSpouseName")
                    //{
                    //    v = v.OrderByDescending(x => x.strSpouseName).ToList();

                    //}
                    
                    //if (sortColumn == "strSexSP")
                    //{
                    //    v = v.OrderByDescending(x => x.strSexSP).ToList();
                    //}
                    //if (sortColumn == "strRelationSP")
                    //{
                    //    v = v.OrderByDescending(x => x.strRelationSP).ToList();
                    //}
                    //if (sortColumn == "intAgeSP")
                    //{
                    //    v = v.OrderByDescending(x => x.intAgeSP).ToList();
                    //}
                    //if (sortColumn == "strAgeBandSP")
                    //{
                    //    v = v.OrderByDescending(x => x.strAgeBandSP).ToList();
                    //}

                    //if (sortColumn == "strFinYearEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.strFinYearEMP).ToList();
                    //}
                    //if (sortColumn == "strBIDRNameEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.strBIDRNameEMP).ToList();
                    //}
                    //if (sortColumn == "intBeneficiaryFullPremiumEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.intBeneficiaryFullPremiumEMP).ToList();
                    //}
                    //if (sortColumn == "intBeneficiaryFullPremiumSP")
                    //{
                    //    v = v.OrderByDescending(x => x.intBeneficiaryFullPremiumSP).ToList();
                    //}
                    //if (sortColumn == "intPremiumAmountTotal")
                    //{
                    //    v = v.OrderByDescending(x => x.intPremiumAmountTotal).ToList();
                    //}
                    if (sortColumn == "IsPaid")
                    {
                        v = v.OrderByDescending(x => x.strStatus).ToList();
                    }

                }

                if (sortColumnDir == "asc")
                {

                    if (sortColumn == "strEmployeeCode")
                    {
                        v = v.OrderBy(x => x.strEmpCode).ToList();
                    }
                    //Self
                    if (sortColumn == "strEmployeeName")
                    {
                        v = v.OrderBy(x => x.strEmployeeName).ToList();

                    }
                    if (sortColumn == "strExEmployeeGradeEMP")
                    {
                        v = v.OrderBy(x => x.strExEmployeeGradeEMP).ToList();
                    }
                    if (sortColumn == "strSexEMP")
                    {
                        v = v.OrderBy(x => x.strSexEMP).ToList();
                    }
                    if (sortColumn == "strRelationEMP")
                    {
                        v = v.OrderBy(x => x.strRelationEMP).ToList();
                    }
                    //if (sortColumn == "intAgeEMP")
                    //{
                    //    v = v.OrderBy(x => x.intAgeEMP).ToList();
                    //}
                    //if (sortColumn == "strAgeBandEMP")
                    //{
                    //    v = v.OrderBy(x => x.strAgeBandEMP).ToList();
                    //}
                    ////Spouse
                    //if (sortColumn == "strSpouseName")
                    //{
                    //    v = v.OrderBy(x => x.strSpouseName).ToList();

                    //}

                    //if (sortColumn == "strSexSP")
                    //{
                    //    v = v.OrderBy(x => x.strSexSP).ToList();
                    //}
                    //if (sortColumn == "strRelationSP")
                    //{
                    //    v = v.OrderBy(x => x.strRelationSP).ToList();
                    //}
                    //if (sortColumn == "intAgeSP")
                    //{
                    //    v = v.OrderBy(x => x.intAgeSP).ToList();
                    //}
                    //if (sortColumn == "strAgeBandSP")
                    //{
                    //    v = v.OrderBy(x => x.strAgeBandSP).ToList();
                    //}

                    //if (sortColumn == "strFinYearEMP")
                    //{
                    //    v = v.OrderBy(x => x.strFinYearEMP).ToList();
                    //}
                    //if (sortColumn == "strBIDRNameEMP")
                    //{
                    //    v = v.OrderBy(x => x.strBIDRNameEMP).ToList();
                    //}
                    //if (sortColumn == "intBeneficiaryFullPremiumEMP")
                    //{
                    //    v = v.OrderBy(x => x.intBeneficiaryFullPremiumEMP).ToList();
                    //}
                    //if (sortColumn == "intBeneficiaryFullPremiumSP")
                    //{
                    //    v = v.OrderBy(x => x.intBeneficiaryFullPremiumSP).ToList();
                    //}
                    //if (sortColumn == "intPremiumAmountTotal")
                    //{
                    //    v = v.OrderBy(x => x.intPremiumAmountTotal).ToList();
                    //}
                    if (sortColumn == "IsPaid")
                    {
                        v = v.OrderBy(x => x.strStatus).ToList();
                    }

                }

            }

            var data = v.Skip(skip).Take(pageSize).ToList();
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult ExEmployeeInsuranceDetails(string id, FormCollection frm, string btnApprove)
        {
            if (Convert.ToInt32(Session["pk_intAdminId"]) == 0)
            {
                return RedirectToAction("Login");
            }
            if (frm["fk_OfficeMasterId"] != "" && frm["fk_OfficeMasterId"] != null)
            {
                int fk_OfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode", fk_OfficeMasterId);
            }
            else
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
            }

            if (frm["ApprovalStatus"] != "" && frm["ApprovalStatus"] != null)
            {
                string ApprovalStatus = frm["ApprovalStatus"];
                if (ApprovalStatus == "Approved")
                {
                    ViewBag.ApprovalStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Approved", Value = "Approved",Selected=true},
                    new SelectListItem { Text = "Not Approved", Value = "Not Approved"}};
                }
                else
                {
                    ViewBag.ApprovalStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Approved", Value = "Approved"},
                    new SelectListItem { Text = "Not Approved", Value = "Not Approved",Selected=true}};

                }

            }
            else
            {
                ViewBag.ApprovalStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Approved", Value = "Approved"},
                    new SelectListItem { Text = "Not Approved", Value = "Not Approved"}
                };
            }

            if (frm["PaymentStatus"] != "" && frm["PaymentStatus"] != null)
            {
                string PaymentStatus = frm["PaymentStatus"];
                if (PaymentStatus == "Paid")
                {
                    ViewBag.PaymentStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Paid", Value = "Paid",Selected=true},
                    new SelectListItem { Text = "Not Paid", Value = "Not Paid"}};
                }
                else
                {
                    ViewBag.PaymentStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Paid", Value = "Paid"},
                    new SelectListItem { Text = "Not Paid", Value = "Not Paid",Selected=true}};

                }

            }
            else
            {
                ViewBag.PaymentStatus = new List<SelectListItem>(){
                    new SelectListItem { Text = "Paid", Value = "Paid"},
                    new SelectListItem { Text = "Not Paid", Value = "Not Paid"}
                };
            }

            if (frm["dtFromDate"] != null && frm["dtFromDate"] != "")
            { ViewBag.dtFromDate = frm["dtFromDate"].ToString(); }

            if (frm["dtToDate"] != null && frm["dtToDate"] != "")
            { ViewBag.dtToDate = frm["dtToDate"].ToString(); }

            Session["fk_OfficeMasterId"] = null;
            Session["ApprovalStatus"] = null;
            Session["PaymentStatus"] = null;            
            Session["dtFromDate"] = null;
            Session["dtToDate"] = null;


            Session["fk_OfficeMasterId"] = frm["fk_OfficeMasterId"];
            Session["ApprovalStatus"] = frm["ApprovalStatus"];
            Session["PaymentStatus"] = frm["PaymentStatus"];
            Session["dtFromDate"] = frm["dtFromDate"];
            Session["dtToDate"] = frm["dtToDate"];

            string btnSubmit = Convert.ToString(frm["newButton"]);
            if (btnSubmit != "" && btnSubmit != null)
            {
                //4 CSV Report
                if (btnSubmit == "Export To Excel Report")
                {

                    string fk_OfficeMasterId = Session["fk_OfficeMasterId"] == null ? "" : Session["fk_OfficeMasterId"].ToString();
                    string PaymentStatus = Session["PaymentStatus"] == null ? "" : Session["PaymentStatus"].ToString();
                    string ApprovalStatus = Session["ApprovalStatus"] == null ? "" : Session["ApprovalStatus"].ToString();
                    string dtFromDate = Session["dtFromDate"] == null ? "" : Session["dtFromDate"].ToString();
                    string dtToDate = Session["dtToDate"] == null ? "" : Convert.ToString(Session["dtToDate"]);

                   
                    var v = obj.VWTransactionInsuranceDetails.Where(x => x.IsActive ==true).ToList();

                    if (!string.IsNullOrEmpty(fk_OfficeMasterId))
                    {
                        int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                        v = v.Where(x => x.fk_intOfficeMasterId == OfficeMasterID).ToList();
                    }
                    if (!string.IsNullOrEmpty(ApprovalStatus))
                    {
                        //int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
                        if (ApprovalStatus == "Approved")
                        {
                            v = v.Where(x => x.IsAdminApproved == true).ToList();
                        }
                        else
                        {
                            v = v.Where(x => x.IsAdminApproved != true).ToList();
                        }
                    }

                    if (!string.IsNullOrEmpty(PaymentStatus))
                    {
                        if (PaymentStatus == "Paid")
                        {
                            v = v.Where(x => x.strStatus == "success").ToList();
                        }
                        else
                        {
                            v = v.Where(x => x.strStatus != "success").ToList();
                        }
                    }

                    if (!string.IsNullOrEmpty(dtFromDate) && !string.IsNullOrEmpty(dtToDate))
                    {
                        DateTime fromdate = Convert.ToDateTime(dtFromDate);
                        DateTime todate = Convert.ToDateTime(dtToDate);
                        v = v.Where(x => x.dtEntryDate >= fromdate && x.dtEntryDate <= todate).ToList();
                    }
                    else if (!string.IsNullOrEmpty(dtFromDate))
                    {
                        DateTime fromdate = Convert.ToDateTime(dtFromDate);
                        v = v.Where(x => x.dtEntryDate >= fromdate && x.dtEntryDate <= DateTime.Today).ToList();
                    }
                    else if (!string.IsNullOrEmpty(dtToDate))
                    {
                        DateTime todate = Convert.ToDateTime(dtToDate);
                        v = v.Where(x => x.dtEntryDate <= todate).ToList();
                    }


                   
                    var sb = new StringBuilder();

                    sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30}",
                     "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", Environment.NewLine);

                    sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19}",
                       "", "", "", "", "", "Ex-Employee Insurance Details Report", "", "", "", "", "", "", "", "", "", "", "", "", "", Environment.NewLine);

                    sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30}",
                      "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", Environment.NewLine);


                    sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30}",

                        "Sl. No.", "Ex-Employee Code", "Office Code", "Ex-Employee Grade", "Ex-Employee Name", "Ex-Employee DOB", "Spouse Name", "Spouse DOB", "Relation", "Gender", "Transaction Id", "Payment Mode", "Premium Status", "Amount", "Ex-Employe Premium Amount(Rs)", "Spouse Premium Amount(Rs)", "PayU Amount", "MihPay Id", "PayU Status", "Error", "Pg Type", "Bank Ref.No.", "Unmapped Status", "PayUMoney Id", "Transaction date", "Total Premium Amount", "Paid Status", "Admin Approval Status", "Approval date", "Admin Remarks", Environment.NewLine);
                    //4 Sl. No
                    int slNo = 1;
                    //4 Sl. No
                    foreach (var record in v)
                    {

                        sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30}",
                         Convert.IsDBNull(slNo) == true ? "" : "\"" + Convert.ToString(slNo) + "\"",
                        //4 Sl. No
                        Convert.IsDBNull(record.strEmpCode) == true ? "" : "\"" + record.strEmpCode + "\"",
                        Convert.IsDBNull(record.strOfficeCode) == true ? "" : "\"" + record.strOfficeCode + "\"",                        
                        Convert.IsDBNull(record.strExEmployeeGradeEMP) == true ? "" : "\"" + record.strExEmployeeGradeEMP + "\"",
                        Convert.IsDBNull(record.strEmployeeName) == true ? "" : "\"" + record.strEmployeeName + "\"",
                        Convert.IsDBNull(record.dtDOBEMP) == true ? "" : "\"" + record.dtDOBEMP + "\"",
                        Convert.IsDBNull(record.strSpouseName) == true ? "" : "\"" + record.strSpouseName + "\"",
                        Convert.IsDBNull(record.dtDOBSP) == true ? "" : "\"" + record.dtDOBSP + "\"",
                        Convert.IsDBNull(record.strRelationEMP) == true ? "" : "\"" + record.strRelationEMP + "\"",
                        Convert.IsDBNull(record.strSexEMP) == true ? "" : "\"" + record.strSexEMP + "\"",
                        Convert.IsDBNull(record.strTransactionsId) == true ? "" : "\"" + record.strTransactionsId + "\"",
                        Convert.IsDBNull(record.strMode) == true ? "" : "\"" + record.strMode + "\"",
                        Convert.IsDBNull(record.strPremiumStatus) == true ? "" : "\"" + record.strPremiumStatus + "\"",
                        Convert.IsDBNull(record.decHCLAmount) == true ? "" : "\"" + record.decHCLAmount + "\"",
                        Convert.IsDBNull(record.EmployeeInsuranceAmount) == true ? "" : "\"" + record.EmployeeInsuranceAmount + "\"",
                        Convert.IsDBNull(record.SpouseInsuranceAmount) == true ? "" : "\"" + record.SpouseInsuranceAmount + "\"",
                        Convert.IsDBNull(record.decPayuAmount) == true ? "" : "\"" + record.decPayuAmount + "\"",
                        Convert.IsDBNull(record.strMihPayId) == true ? "" : "\"" + record.strMihPayId + "\"",
                        Convert.IsDBNull(record.strStatus) == true ? "" : "\"" + record.strStatus + "\"",
                        Convert.IsDBNull(record.strError) == true ? "" : "\"" + record.strError + "\"",                        
                        Convert.IsDBNull(record.strPgType) == true ? "" : "\"" + record.strPgType + "\"",
                        Convert.IsDBNull(record.strBankRefNum) == true ? "" : "\"" + record.strBankRefNum + "\"",
                        Convert.IsDBNull(record.strUnmappedstatus) == true ? "" : "\"" + record.strUnmappedstatus + "\"",
                        Convert.IsDBNull(record.strPayUMoneyId) == true ? "" : "\"" + record.strPayUMoneyId + "\"",
                        (record.dtTransactionsDate == null) == true ? "" : "\"" + record.dtTransactionsDate + "\"",
                        Convert.IsDBNull(record.decHCLAmount) == true ? "" : "\"" + record.decHCLAmount + "\"",
                        Convert.IsDBNull(record.strStatus) == true ? "" : "\"" + record.strStatus + "\"",
                        Convert.IsDBNull(record.IsAdminApproved) == true ? "" : "\"" + record.IsAdminApproved + "\"",
                        (record.dtAdminApprovedDate == null) == true ? "" : "\"" + record.dtAdminApprovedDate.Value.ToShortDateString() + "\"",
                        Convert.IsDBNull(record.strRemarks) == true ? "" : "\"" + record.strRemarks + "\"",
                        Environment.NewLine);
                        //4 Sl. No
                        slNo++;
                        //4 Sl. No
                    }

                    //Get Current Response  
                    var response = System.Web.HttpContext.Current.Response;
                    response.BufferOutput = true;
                    response.Clear();
                    response.ClearHeaders();
                    response.ContentEncoding = Encoding.Unicode;
                    Response.HeaderEncoding = Encoding.UTF8;
                    //Response.BinaryWrite(Encoding.Unicode.GetPreamble());
                    response.AddHeader("content-disposition", "attachment;filename=ExEmployeeInsuranceDetailsReport.CSV ");
                    //response.ContentType = "text/plain";
                    Response.ContentType = "application/csv";
                    response.Write(sb.ToString());
                    response.End();

                }
                //4 CSV Report
            }
                return View();
        }

        public ActionResult EmpInsuranceDetails(int id)
        {
            
            var objInsurance = obj.VWTransactionInsuranceDetails.Where(x => x.pk_intTransactionsId == id).ToList();
            ViewBag.InsuranceDetails = objInsurance;
            ViewBag.strRemarks = objInsurance.FirstOrDefault().strRemarks;

            return View();
        }
        [HttpPost]
        public ActionResult EmpInsuranceDetails(int id, FormCollection frm, string btnSubmit)
        {
            
            //var objInsuranceTranVw = obj.VW_TransactionsExEmployee.Where(x => x.pk_intTransactionsId == id).ToList();
            var objInsuranceTranVw = obj.VWTransactionInsuranceDetails.Where(x => x.pk_intTransactionsId == id).ToList();
            var objInsuranceTran = obj.tbl_transactions.Where(x => x.pk_intTransactionsId == id).FirstOrDefault();
            ViewBag.InsuranceDetails = objInsuranceTranVw;
            int checkduplicate = obj.tbl_transactions.Where(x => x.pk_intTransactionsId == id && x.strStatus == "success" && x.IsAdminApproved == true).Count();

            if (btnSubmit == "Reject")
            {
                objInsuranceTran.IsAdminApproved = false;
                objInsuranceTran.dtAdminApprovedDate = null;
                objInsuranceTran.dtAdminRejectedDate = current;
            }
            else
            {
                if (checkduplicate == 0)
                {
                    ViewBag.UserFlag = false;
                }
                else
                {
                    ViewBag.UserFlag = true;
                }
                objInsuranceTran.IsAdminApproved = true;
                objInsuranceTran.dtAdminApprovedDate = current;
                
            }
            objInsuranceTran.strRemarks = frm["strRemarks"];
            obj.Entry(objInsuranceTran).State = EntityState.Modified;
            obj.SaveChanges();
            ViewBag.strRemarks = frm["strRemarks"];
            ViewBag.Message = "Insurance  Status is Checked";
            return View();
        }

        #endregion

        #region BIDR
        public ActionResult BIDRDetails(int? id)
        {
            
            tbl_mstBIDR BIDR = new tbl_mstBIDR();
            if (id != null)
            {
                BIDR = obj.tbl_mstBIDR.Where(x => x.pk_intBIDRId == id).FirstOrDefault();
                 
            }
           // ViewBag.fkIntProjectId = new SelectList(obj.tbl_mst_Project.Where(x => x.IsActive == true).ToList(), "Pk_intID", "strProjectName", category.fkIntProjectId);
            return View(BIDR);
            
        }
        [HttpPost]
        public ActionResult BIDRDetails(tbl_mstBIDR tbl_mstBIDR,FormCollection frm)
        {
            //ViewBag.fkIntProjectId = new SelectList(obj.tbl_mst_Project.Where(x => x.IsActive == true).ToList(), "Pk_intID", "strProjectName", category.fkIntProjectId);

            if (ModelState.IsValid)
            {
                if (tbl_mstBIDR.pk_intBIDRId == 0)
                {
                    //if(frm["ActiveStatus"] == "YES")
                    //{ tbl_mstBIDR.IsActive = true; }
                    //else 
                    //{ tbl_mstBIDR.IsActive = false; }
                    tbl_mstBIDR.dtEntryDate = current;
                    obj.tbl_mstBIDR.Add(tbl_mstBIDR);
                    obj.SaveChanges();
                }
                else
                {
                    //if (frm["ActiveStatus"] == "YES")
                    //{ tbl_mstBIDR.IsActive = true; }
                    //else
                    //{ tbl_mstBIDR.IsActive = false; }
                    tbl_mstBIDR.dtUpdateDate = current;
                    obj.Entry(tbl_mstBIDR).State = EntityState.Modified;
                    obj.SaveChanges();
                }
                ViewBag.Message = string.Format("Data Saved Successfully");
                return RedirectToAction("BIDRDetailsList");
            }
            return View(tbl_mstBIDR);           
        }
        public ActionResult BIDRDetailsList()
        {
            return View(obj.tbl_mstBIDR.OrderByDescending(x => x.pk_intBIDRId).ToList());            
        }
        #endregion

        #region Insurance
        public ActionResult AddInsuranceDetails(int? id)
        {
            ViewBag.fk_FinYearId = new SelectList(obj.tbl_mstFinancialYear.Where(x => x.IsActive == true).ToList(), "pk_intFinYearId", "strFinYear");
            ViewBag.fk_intBIDRId = new SelectList(obj.tbl_mstBIDR.Where(x => x.IsActive == true).ToList(), "pk_intBIDRId", "strBIDRName");
            ViewBag.fk_AgeBandId = new SelectList(obj.tbl_mstAgeBand.Where(x => x.IsActive == true).ToList(), "pk_AgeBand", "strAgeBand");
            
                
            tbl_mstInsuranceSlab objInsurance = new tbl_mstInsuranceSlab();
            if (id != null)
            {
                objInsurance = obj.tbl_mstInsuranceSlab.Where(x => x.pk_intInsuranceId == id).FirstOrDefault();
                ViewBag.fk_FinYearId = new SelectList(obj.tbl_mstFinancialYear.Where(x => x.IsActive == true).ToList(), "pk_intFinYearId", "strFinYear", objInsurance.fk_FinYearId);               
                ViewBag.fk_intBIDRId = new SelectList(obj.tbl_mstBIDR.Where(x => x.IsActive == true).ToList(), "pk_intBIDRId", "strBIDRName", objInsurance.fk_intBIDRId);
                ViewBag.fk_AgeBandId = new SelectList(obj.tbl_mstAgeBand.Where(x => x.IsActive == true).ToList(), "pk_AgeBand", "strAgeBand", objInsurance.fk_AgeBandId);
            }
            
            return View(objInsurance);

        }
        [HttpPost]
        public ActionResult AddInsuranceDetails(tbl_mstInsuranceSlab tbl_mstInsuranceSlab, FormCollection frm)
        {
            ViewBag.fk_FinYearId = new SelectList(obj.tbl_mstFinancialYear.Where(x => x.IsActive == true).ToList(), "pk_intFinYearId", "strFinYear", tbl_mstInsuranceSlab.fk_FinYearId);
            ViewBag.fk_intBIDRId = new SelectList(obj.tbl_mstBIDR.Where(x => x.IsActive == true).ToList(), "pk_intBIDRId", "strBIDRName", tbl_mstInsuranceSlab.fk_intBIDRId);
            ViewBag.fk_AgeBandId = new SelectList(obj.tbl_mstAgeBand.Where(x => x.IsActive == true).ToList(), "pk_AgeBand", "strAgeBand", tbl_mstInsuranceSlab.fk_AgeBandId);

            if (ModelState.IsValid)
            {
                if (tbl_mstInsuranceSlab.pk_intInsuranceId == 0)
                {
                    //if (frm["ActiveStatus"] == "YES")
                    //{ tbl_mstInsuranceSlab.IsActive = true; }
                    //else
                    //{ tbl_mstInsuranceSlab.IsActive = false; }
                    tbl_mstInsuranceSlab.dtEntryDate = current;
                    obj.tbl_mstInsuranceSlab.Add(tbl_mstInsuranceSlab);
                    obj.SaveChanges();
                }
                else
                {
                    //if (frm["ActiveStatus"] == "YES")
                    //{ tbl_mstInsuranceSlab.IsActive = true; }
                    //else
                    //{ tbl_mstInsuranceSlab.IsActive = false; }
                    tbl_mstInsuranceSlab.dtUpdateDate = current;
                    obj.Entry(tbl_mstInsuranceSlab).State = EntityState.Modified;
                    obj.SaveChanges();
                }
                ViewBag.Message = string.Format("Data Saved Successfully");
                return RedirectToAction("InsuranceDetailsList");
            }
            return View(tbl_mstInsuranceSlab);
        }
        public ActionResult InsuranceDetailsList()
        {
            return View(obj.VW_InsuranceBIDRAgeBand.OrderByDescending(x => x.IsActive==true).ToList());
        }

        public ActionResult GetDataFromInsurance(string arrToString)
        {
            if (arrToString != null)
            {
                using (var db = new HCLExEmployeeContext())
                {
                    db.tbl_mstInsuranceSlab
                      .Where(x => arrToString.Contains(x.pk_intInsuranceId.ToString()))
                      .ToList()
                      .ForEach(a => a.IsActive = false);
                   
                    db.SaveChanges();

                    
                }
            }
           

            return Json(new { message = "", JsonRequestBehavior.AllowGet });

        }

        #endregion

        #region Financial year

        public ActionResult FinancialYear(int? id)
        {

            tbl_mstFinancialYear objFinancialYear = new tbl_mstFinancialYear();
            if (id != null)
            {
                objFinancialYear = obj.tbl_mstFinancialYear.Where(x => x.pk_intFinYearId == id).FirstOrDefault();

            }
            return View(objFinancialYear);
        }
        [HttpPost]
        public ActionResult FinancialYear(tbl_mstFinancialYear tbl_mstFinancialYear, FormCollection frm)
        {
            if (ModelState.IsValid)
            {
                if (tbl_mstFinancialYear.pk_intFinYearId == 0)
                {
                    //if (frm["ActiveStatus"] == "YES")
                    //{ tbl_mstFinancialYear.IsActive = true; }
                    //else
                    //{ tbl_mstFinancialYear.IsActive = false; }
                    tbl_mstFinancialYear.dtEntryDate = current;
                    obj.tbl_mstFinancialYear.Add(tbl_mstFinancialYear);
                    obj.SaveChanges();
                }
                else
                {
                    //if (frm["ActiveStatus"] == "YES")
                    //{ tbl_mstFinancialYear.IsActive = true; }
                    //else
                    //{ tbl_mstFinancialYear.IsActive = false; }
                    tbl_mstFinancialYear.dtUpdateDate = current;
                    obj.Entry(tbl_mstFinancialYear).State = EntityState.Modified;
                    obj.SaveChanges();
                }
                ViewBag.Message = string.Format("Data Saved Successfully");
                return RedirectToAction("FinancialYearDetailsList");
            }
            return View(tbl_mstFinancialYear);
        }
        public ActionResult FinancialYearDetailsList()
        {
            return View(obj.tbl_mstFinancialYear.OrderByDescending(x => x.pk_intFinYearId).ToList());
        }
        #endregion

        #region Insurance Premium Details List
        public ActionResult InsurancePremiumDetailsList()
        {
           
                int OfficeMasterId = Convert.ToInt32(Session["intOfficeMasterIdLogin"]);

                if (Convert.ToInt32(Session["pk_intAdminId"]) == 0)
                {
                    return RedirectToAction("Login");
                }
                if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["AdminDispalayName"]) != "superadmin@gmail.com")
                {
                    ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                  
                }
                else if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["AdminDispalayName"]) == "superadmin@gmail.com")
                {
                    ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                }
                else
                {
                    ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
                }
                return View();
             }

        public ActionResult LoadInsuranceDetailsList()
        {
            string fk_OfficeMasterId = "";
            if (Session["intOfficeMasterIdLogin"] != null)
            {
                fk_OfficeMasterId = Session["intOfficeMasterIdLogin"].ToString();
            }
            else
            {
                fk_OfficeMasterId = Session["fk_OfficeMasterId"] == null ? "" : Session["fk_OfficeMasterId"].ToString();
            }


            
            string dtFromDate = Session["dtFromDate"] == null ? "" : Session["dtFromDate"].ToString();
            string dtToDate = Session["dtToDate"] == null ? "" : Convert.ToString(Session["dtToDate"]);
            string strStatus = Session["strStatus"] == null ? "" : Session["strStatus"].ToString();

            var draw = Request.Form.GetValues("draw").FirstOrDefault();
            var start = Request.Form.GetValues("start").FirstOrDefault();
            var length = Request.Form.GetValues("length").FirstOrDefault();


            var sortColumn = Request.Form.GetValues("columns[" + Request.Form.GetValues("order[0][column]").FirstOrDefault() + "][name]").FirstOrDefault();
            var sortColumnDir = Request.Form.GetValues("order[0][dir]").FirstOrDefault();


            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            //var v = obj.VWExEmployeeInsuranceDetails.Where(x => x.IsActive == true ).ToList();
            var v = obj.VW_InsuranceBIDRAgeBand.Where(x => x.IsActive == true).ToList();

            //if (!string.IsNullOrEmpty(fk_OfficeMasterId))
            //{
            //    int OfficeMasterID = Convert.ToInt32(fk_OfficeMasterId);
            //    v = v.Where(x => x.fk_intOfficeMasterId == OfficeMasterID).ToList();
            //}
         
            //if (!string.IsNullOrEmpty(dtFromDate) && !string.IsNullOrEmpty(dtToDate))
            //{
            //    DateTime fromdate = Convert.ToDateTime(dtFromDate);
            //    DateTime todate = Convert.ToDateTime(dtToDate);
            //    v = v.Where(x => x.dtEntryDate >= fromdate && x.dtEntryDate <= todate).ToList();
            //}
            //else if (!string.IsNullOrEmpty(dtFromDate))
            //{
            //    DateTime fromdate = Convert.ToDateTime(dtFromDate);
            //    v = v.Where(x => x.dtEntryDate >= fromdate && x.dtEntryDate <= DateTime.Today).ToList();
            //}
            //else if (!string.IsNullOrEmpty(dtToDate))
            //{
            //    DateTime todate = Convert.ToDateTime(dtToDate);
            //    v = v.Where(x => x.dtEntryDate <= todate).ToList();
            //}
            string search = Request.Form.GetValues("search[value]").FirstOrDefault();
            if (!(string.IsNullOrEmpty(search)))
            {

                v = v.Where(p =>

                SafeToLower(p.strBIDRName).Contains(search.ToLower()) ||
                SafeToLower(p.strAgeBand).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intTotalPremiumAmount)).Contains(search.ToLower()) ||                
                SafeToLower(Convert.ToString(p.intBeneficiaryFullPremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intJanuaryPremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intFebruaryPremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intMarchPremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intAprilPremium)).Contains(search.ToLower()) ||

                SafeToLower(Convert.ToString(p.intMayPremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intJunePremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intJulyPremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intAugustPremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intSeptemberPremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intOctoberPremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intNovemberPremium)).Contains(search.ToLower()) ||
                SafeToLower(Convert.ToString(p.intDecemberPremium)).Contains(search.ToLower()) ||                
                SafeToLower(p.IsActive.ToString()).Contains(search.ToLower()) 
                ).ToList();
            }
            recordsTotal = v.Count();

            //SORT
            if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDir)))
            {

                if (sortColumnDir == "desc")
                {

                    if (sortColumn == "strAgeBand")
                    {
                        v = v.OrderByDescending(x => x.strAgeBand).ToList();
                    }
                    //Self
                    if (sortColumn == "intTotalPremiumAmount")
                    {
                        v = v.OrderByDescending(x => x.intTotalPremiumAmount).ToList();

                    }
                    if (sortColumn == "intBeneficiaryFullPremium")
                    {
                        v = v.OrderByDescending(x => x.intBeneficiaryFullPremium).ToList();
                    }
                    //if (sortColumn == "strSexEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.strSexEMP).ToList();
                    //}
                    //if (sortColumn == "strRelationEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.strRelationEMP).ToList();
                    //}
                    //if (sortColumn == "intAgeEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.intAgeEMP).ToList();
                    //}
                    //if (sortColumn == "strAgeBandEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.strAgeBandEMP).ToList();
                    //}
                    ////Spouse
                    //if (sortColumn == "strSpouseName")
                    //{
                    //    v = v.OrderByDescending(x => x.strSpouseName).ToList();

                    //}

                    //if (sortColumn == "strSexSP")
                    //{
                    //    v = v.OrderByDescending(x => x.strSexSP).ToList();
                    //}
                    //if (sortColumn == "strRelationSP")
                    //{
                    //    v = v.OrderByDescending(x => x.strRelationSP).ToList();
                    //}
                    //if (sortColumn == "intAgeSP")
                    //{
                    //    v = v.OrderByDescending(x => x.intAgeSP).ToList();
                    //}
                    //if (sortColumn == "strAgeBandSP")
                    //{
                    //    v = v.OrderByDescending(x => x.strAgeBandSP).ToList();
                    //}

                    //if (sortColumn == "strFinYearEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.strFinYearEMP).ToList();
                    //}
                    //if (sortColumn == "strBIDRNameEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.strBIDRNameEMP).ToList();
                    //}
                    //if (sortColumn == "intBeneficiaryFullPremiumEMP")
                    //{
                    //    v = v.OrderByDescending(x => x.intBeneficiaryFullPremiumEMP).ToList();
                    //}
                    //if (sortColumn == "intBeneficiaryFullPremiumSP")
                    //{
                    //    v = v.OrderByDescending(x => x.intBeneficiaryFullPremiumSP).ToList();
                    //}
                    //if (sortColumn == "intPremiumAmountTotal")
                    //{
                    //    v = v.OrderByDescending(x => x.intPremiumAmountTotal).ToList();
                    //}
                    //if (sortColumn == "IsPaid")
                    //{
                    //    v = v.OrderByDescending(x => x.strStatus).ToList();
                    //}

                }

                if (sortColumnDir == "asc")
                {

                    if (sortColumn == "strAgeBand")
                    {
                        v = v.OrderBy(x => x.strAgeBand).ToList();
                    }
                    //Self
                    if (sortColumn == "intTotalPremiumAmount")
                    {
                        v = v.OrderBy(x => x.intTotalPremiumAmount).ToList();

                    }
                    if (sortColumn == "intBeneficiaryFullPremium")
                    {
                        v = v.OrderBy(x => x.intBeneficiaryFullPremium).ToList();
                    }
                    //if (sortColumn == "strSexEMP")
                    //{
                    //    v = v.OrderBy(x => x.strSexEMP).ToList();
                    //}
                    //if (sortColumn == "strRelationEMP")
                    //{
                    //    v = v.OrderBy(x => x.strRelationEMP).ToList();
                    //}
                    //if (sortColumn == "intAgeEMP")
                    //{
                    //    v = v.OrderBy(x => x.intAgeEMP).ToList();
                    //}
                    //if (sortColumn == "strAgeBandEMP")
                    //{
                    //    v = v.OrderBy(x => x.strAgeBandEMP).ToList();
                    //}
                    ////Spouse
                    //if (sortColumn == "strSpouseName")
                    //{
                    //    v = v.OrderBy(x => x.strSpouseName).ToList();

                    //}

                    //if (sortColumn == "strSexSP")
                    //{
                    //    v = v.OrderBy(x => x.strSexSP).ToList();
                    //}
                    //if (sortColumn == "strRelationSP")
                    //{
                    //    v = v.OrderBy(x => x.strRelationSP).ToList();
                    //}
                    //if (sortColumn == "intAgeSP")
                    //{
                    //    v = v.OrderBy(x => x.intAgeSP).ToList();
                    //}
                    //if (sortColumn == "strAgeBandSP")
                    //{
                    //    v = v.OrderBy(x => x.strAgeBandSP).ToList();
                    //}

                    //if (sortColumn == "strFinYearEMP")
                    //{
                    //    v = v.OrderBy(x => x.strFinYearEMP).ToList();
                    //}
                    //if (sortColumn == "strBIDRNameEMP")
                    //{
                    //    v = v.OrderBy(x => x.strBIDRNameEMP).ToList();
                    //}
                    //if (sortColumn == "intBeneficiaryFullPremiumEMP")
                    //{
                    //    v = v.OrderBy(x => x.intBeneficiaryFullPremiumEMP).ToList();
                    //}
                    //if (sortColumn == "intBeneficiaryFullPremiumSP")
                    //{
                    //    v = v.OrderBy(x => x.intBeneficiaryFullPremiumSP).ToList();
                    //}
                    //if (sortColumn == "intPremiumAmountTotal")
                    //{
                    //    v = v.OrderBy(x => x.intPremiumAmountTotal).ToList();
                    //}
                    //if (sortColumn == "IsPaid")
                    //{
                    //    v = v.OrderBy(x => x.strStatus).ToList();
                    //}

                }

            }

            var data = v.Skip(skip).Take(pageSize).ToList();
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data }, JsonRequestBehavior.AllowGet);
        }
        #endregion
        public ActionResult TogglePaymentButton()
        {
            var  objBttonFeature = obj.tbl_PaymentButtonFeatures.OrderByDescending(x => x.pk_intpaymenyButtonFeatureId).FirstOrDefault();
            if(objBttonFeature!=null)
            { 
            ViewBag.userflag = objBttonFeature.IsEnabledPaymentButton;
            }
            return View();
        }
        [HttpPost]
        public ActionResult TogglePaymentButton(FormCollection frm,string strButtonName)
        {
            var objBttonFeature = obj.tbl_PaymentButtonFeatures.OrderByDescending(x => x.pk_intpaymenyButtonFeatureId).FirstOrDefault();
            if (objBttonFeature != null)
            {
                ViewBag.userflag = objBttonFeature.IsEnabledPaymentButton;
            }
            bool IsEnabledButton =false;
            switch (strButtonName)
            {
                case "Activate":
                    IsEnabledButton = true;
                    break;
                case "Deactivate":

                    IsEnabledButton = false;
                    break;
            }
            string connectionstring = ConfigurationManager.ConnectionStrings["HCLExEmployeeEntities"].ToString();
            using(SqlConnection con = new SqlConnection(connectionstring))
            {
                string query = "INSERT INTO tbl_PaymentButtonFeatures (IsEnabledPaymentButton,dtEntrydate) VALUES(@IsEnabledPaymentButton,@dtEntrydate) ";

                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@IsEnabledPaymentButton", IsEnabledButton);
                command.Parameters.AddWithValue("@dtEntrydate", current);
                try
                {
                    con.Open();
                    command.ExecuteNonQuery();
                     objBttonFeature = obj.tbl_PaymentButtonFeatures.OrderByDescending(x => x.pk_intpaymenyButtonFeatureId).FirstOrDefault();
                    if (objBttonFeature != null)
                    {
                        ViewBag.userflag = objBttonFeature.IsEnabledPaymentButton;
                    }
                }
                catch(Exception e)
                {

                }
            }
            
            return View();
        }
        #region Change Password
        //[HCLCPRMS.RouteConfig.NoDirectAccess]
        public ActionResult ChangePassword()
        {
            if (Convert.ToInt32(Session["pk_intAdminId"]) == 0)
            {                
                return RedirectToAction("Login", "Admin");
            }
            int OfficeMasterId = Convert.ToInt32(Session["intOfficeMasterIdLogin"]);
            
            if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["strDesignation"]) != "SuperAdmin")
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.EmployeeCode = new SelectList(obj.tbl_mstExEmployeeProfileDetails.Where(x => x.IsActive == true && x.fk_intOfficeMasterId == OfficeMasterId).ToList(), "strEmployeeCode", "strEmployeeCode");

            }
            else if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["strDesignation"]) == "SuperAdmin")
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.EmployeeCode = new SelectList(obj.tbl_mstExEmployeeProfileDetails.Where(x => x.IsActive == true && x.fk_intOfficeMasterId == OfficeMasterId).ToList(), "strEmployeeCode", "strEmployeeCode");
            }
            else
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.EmployeeCode = new SelectList(obj.tbl_mstExEmployeeProfileDetails.Where(x => x.IsActive == true).ToList(), "strEmployeeCode", "strEmployeeCode");
            }

            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ChangePassword(FormCollection frm)
        {
            int OfficeMasterId = Convert.ToInt32(Session["intOfficeMasterIdLogin"]);

            if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["strDesignation"]) != "SuperAdmin")
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.EmployeeCode = new SelectList(obj.tbl_mstExEmployeeProfileDetails.Where(x => x.IsActive == true && x.fk_intOfficeMasterId == OfficeMasterId).ToList(), "strEmployeeCode", "strEmployeeCode");

            }
            else if (Session["intOfficeMasterIdLogin"] != null && Convert.ToString(Session["strDesignation"]) == "SuperAdmin")
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true && x.pk_intOfficeId == OfficeMasterId).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.EmployeeCode = new SelectList(obj.tbl_mstExEmployeeProfileDetails.Where(x => x.IsActive == true && x.fk_intOfficeMasterId == OfficeMasterId).ToList(), "strEmployeeCode", "strEmployeeCode");
            }
            else
            {
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
                ViewBag.EmployeeCode = new SelectList(obj.tbl_mstExEmployeeProfileDetails.Where(x => x.IsActive == true).ToList(), "strEmployeeCode", "strEmployeeCode");
            }
            int OfficeId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
            string EmployeeCode = frm["EmployeeCode"];
            var objProfileEmp = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.fk_intOfficeMasterId == OfficeId && x.strEmployeeCode == EmployeeCode && x.IsActive == true).FirstOrDefault();
            objProfileEmp.strPassword = EmployeeCode;
            obj.Entry(objProfileEmp).State = EntityState.Modified;
            obj.SaveChanges();
            return RedirectToAction("Dashboard");
        }
        #endregion

        #region Age Updation and New to Old Status
        public ActionResult AgeUpdation()
        {
            var objBeneficiaryAsOndate = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.IsActive.Value == true).FirstOrDefault().dtAsOnDate;
            ViewBag.AsonDate = objBeneficiaryAsOndate.Value.ToShortDateString();
            var CurrentYear = objBeneficiaryAsOndate.Value.AddYears(1).Year + "-01-01";
            ViewBag.updationdate = "01-01-" + objBeneficiaryAsOndate.Value.AddYears(1).Year;
            return View();

        }
        [HttpPost]
        public ActionResult AgeUpdation(FormCollection frm)
        {
           var objBeneficiaryAsOndate = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.IsActive.Value == true).FirstOrDefault().dtAsOnDate;
           int Year= Convert.ToInt32(frm["updationdate"].Substring(6));
            ViewBag.Year = Year;
            if (objBeneficiaryAsOndate.Value.Year == Year)
            {
                ViewBag.Message1 = string.Format("Age Already Updated");
            }
            else
            {
                
             var currentYear = objBeneficiaryAsOndate.Value.AddYears(1).Year + "-01-01";
            string cnnString = System.Configuration.ConfigurationManager.ConnectionStrings["HCLExEmployeeEntities"].ConnectionString;

             SqlConnection cnn = new SqlConnection(cnnString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = cnn;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "sp_AgeUpdation";
            //add any parameters the stored procedure might require
            cmd.Parameters.AddWithValue("@CurrentYear", currentYear);
            //cmd.Parameters.AddWithValue("@CurrentYear", "2026-01-01"); //for testing

            cnn.Open();
            cmd.ExecuteScalar();
            cnn.Close();
            ViewBag.Message = string.Format("Age Updated Successfully");
            return View();

            }
            return View();
        }

        public ActionResult NewtoOldStatus()
        {
            var CurrentYear = current.Year + "-01-01";
            ViewBag.updationdate = "01-01-" + current.Year;
            
            return View();

        }
        [HttpPost]
        public ActionResult NewtoOldStatus(FormCollection frm)
        {
            DateTime PaymentOptDate = new DateTime();
            if (frm["dtPaymentOptDate"] != "")
            {
                PaymentOptDate = Convert.ToDateTime(frm["dtPaymentOptDate"]);
            }
            //var currentYear = current.Year + "-01-01";
            string cnnString = System.Configuration.ConfigurationManager.ConnectionStrings["HCLExEmployeeEntities"].ConnectionString;

            SqlConnection cnn = new SqlConnection(cnnString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = cnn;
            cmd.CommandType = CommandType.StoredProcedure;
            if (frm["dtPaymentOptDate"] != "")
            {
                cmd.Parameters.Add("@PaymentOptDate", SqlDbType.DateTime).Value = PaymentOptDate;
            }
            
            cmd.CommandText = "sp_ChangeNewtoOldStatus";
            

            cnn.Open();
            object o= cmd.ExecuteScalar();
            cnn.Close();
            ViewBag.Message = string.Format("New to Old Status Updated Successfully");
            return View();

        }
        #endregion
        public ActionResult GetEmpCodebyOfficeId(int OfficeId)
        {
            var EmpcodeList = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.IsActive == true && x.fk_intOfficeMasterId == OfficeId).ToList();
            return new JsonResult { Data = EmpcodeList, MaxJsonLength = Int32.MaxValue };
        }

        public ActionResult Logout()
        {
            HttpCookie cookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            Request.Cookies.Clear();
            Session["Pk_intID"] = "0";
            Session["fk_OfficeMasterId"] = "0";
            Session["fk_intAgeBand"] = "0";
            Session["intOfficeMasterIdLogin"] = "0";
            Session.Clear();

            return RedirectToAction("Login");
        }

    }
}
