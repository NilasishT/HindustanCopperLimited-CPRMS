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
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Security.Cryptography;
//using Microsoft.Office.Interop.Excel;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Reflection;


//using Org.BouncyCastle.Asn1.Cmp;

namespace HCLExEmployee.Controllers
{
    //Restricted to Direct Access & URL Access
    //[HCLExEmployee.RouteConfig.NoDirectAccess]
    //Restricted to Direct Access & URL Access

    public class ExEmployeeController : Controller
    {
        //
        // GET: /ExEmployee/

        DateTime current = DateTime.UtcNow + TimeSpan.Parse("05:30:00");
        HCLExEmployeeContext obj = new HCLExEmployeeContext();
        public void recaptcha()
        {
            Random r = new Random();
            int num1 = r.Next(1, 50);
            int num2 = r.Next(1, 10);
            Session["query"] = num1 + "+" + num2;
            Session["ans"] = num1 + num2;
        }



        //ReCaptcha
        [HttpPost]
        public ActionResult ReCaptcha()
        {
            Random r = new Random();
            int num1 = r.Next(1, 09);
            int num2 = r.Next(1, 09);
            string query = num1 + "+" + num2 + " = ?";
            Session["query"] = num1 + "+" + num2;
            Session["ans"] = num1 + num2;
            return Json(query, JsonRequestBehavior.AllowGet);

        }
        //ReCaptcha



        //From Applicant Controller
        public ActionResult Login()
        {
            recaptcha();
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Login(FormCollection frm)
        {
           string EmpCode = frm["strEmployeeCode"];
           string Password = frm["strPassword"];
            //if (EmpCode != "" && EmpCode != null && Password != "" && Password != null)
            //{
                if (Session["ans"].ToString() != frm["answer"])
                {
                    //captcha
                    recaptcha();
                    //captcha
                    ViewBag.Message = string.Format("Wrong answer.");
                    return View();
                }
                else if (obj.tbl_mstExEmployeeProfileDetails.Where(a => a.strEmployeeCode == EmpCode && (a.strVerify == null || a.strVerify == "No")).Count() > 0)
                {
                    int profId = obj.tbl_mstExEmployeeProfileDetails.Where(a => a.strEmployeeCode == EmpCode).FirstOrDefault().pk_intEmployeeId;
                    return RedirectToAction("Verification/" + profId);
                }
               var loginuser = obj.tbl_mstExEmployeeProfileDetails.Where(a => a.strEmployeeCode.Equals(EmpCode) && a.strPassword.Equals(Password) && a.IsActive == true).FirstOrDefault();
                if (loginuser != null)
                {
                    Session["Pk_intID"] = loginuser.pk_intEmployeeId.ToString();
                    Session["strName"] = loginuser.strEmployeeName;
                if(loginuser.strPremiumStatus == "Single Premium( Spouse Only)" && loginuser.IsEmployeeExpired==true)
                { Session["strName"] = loginuser.strSpouseName; }
                 if(Convert.ToString(Session["strName"]) == "" || Session["strName"] ==null )
                    {
                        Session["strName"] = loginuser.strSpouseName;
                    }
                    Session["strEmployeeCode"] = loginuser.strEmployeeCode;
                if (loginuser.strPassword == loginuser.strEmployeeCode)
                {
                    return RedirectToAction("ChangePassword");
                }
                else
                {
                    return RedirectToAction("Dashboard");
                }
                }
            //}
             
            else
            {
                //captcha
                recaptcha();
                //captcha
                ViewBag.Message = string.Format("Invalid User Name or Password.");
                return View();
            }
           
        }
        public ActionResult Login_Old()
        {
            //return Redirect(string.Format("https://demo.dfssolutions.com/home/index", new { emailId = "bhashkarghosh01@gmail.com", subject="Complete your's registration.",message="Please click on link",redirectUrl="http://202.159.215.253/Account/Register"}));            //string Email = "bhashkarghosh01@gmail.com";
            //return new RedirectResult(string.Format("https://demo.dfssolutions.com/home/index?emailId=" + Email + "&subject=Complete your's registration.&message=Please click on link : &redirectUrl=http://202.159.215.253/Account/Register"));

            recaptcha();
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Login_Old(tbl_mstExEmployeeProfileDetails tbl_mstExEmployeeProfileDetails, FormCollection frm)
        {
            var loginuser = obj.tbl_mstExEmployeeProfileDetails.Where(a => a.strEmployeeCode.Equals(tbl_mstExEmployeeProfileDetails.strEmployeeCode) && a.strPassword.Equals(tbl_mstExEmployeeProfileDetails.strPassword) && a.IsActive == true).FirstOrDefault();
            if (loginuser != null)
            {
                Session["Pk_intID"] = loginuser.pk_intEmployeeId.ToString();
                Session["strName"] = loginuser.strEmployeeName;
                Session["strEmployeeCode"] = loginuser.strEmployeeCode;
                return RedirectToAction("Dashboard");
            }
            else if (Session["ans"].ToString() != frm["answer"])
            {
                //captcha
                recaptcha();
                //captcha
                ViewBag.Message = string.Format("Wrong answer.");
                return View();
            }
            else if (obj.tbl_mstExEmployeeProfileDetails.Where(a => a.strEmployeeCode == tbl_mstExEmployeeProfileDetails.strEmployeeCode && (a.strVerify==null || a.strVerify=="No")).Count() > 0)
            {
              int profId =  obj.tbl_mstExEmployeeProfileDetails.Where(a => a.strEmployeeCode == tbl_mstExEmployeeProfileDetails.strEmployeeCode).FirstOrDefault().pk_intEmployeeId;                
                    return RedirectToAction("Verification/" + profId);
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

        public ActionResult Logout()
        {
            HttpCookie cookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            Request.Cookies.Clear();
            Session["Pk_intID"] = "0";
            return RedirectToAction("Login", "ExEmployee");
        }

        #region Change Password
        //[HCLCPRMS.RouteConfig.NoDirectAccess]
        public ActionResult ChangePassword()
        {
            if (Convert.ToInt32(Session["Pk_intID"]) == 0)
            {
                ViewBag.Message = "Please Complete Registration";
                return RedirectToAction("Login", "ExEmployee");
            }

            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ChangePassword(FormCollection frm)
        {
            try
            {
                int Pk_intID = Convert.ToInt32(Session["Pk_intID"].ToString());
                string password = frm["strUsercurrentPwd"].ToString();
                var EmployeeRegistration = obj.tbl_mstExEmployeeProfileDetails.Where(a => a.pk_intEmployeeId.Equals(Pk_intID) && a.strPassword.Equals(password) && a.strVerify == "Yes").FirstOrDefault();
                if(EmployeeRegistration.strPassword == Convert.ToString(frm["strUserPwd"]))
                  { 
                    ViewBag.Message = string.Format("New Password and Old Password cannot be Same, Please Enter New Password");
                    return View(EmployeeRegistration);
                }
                if (ModelState.IsValid)
                {
                    if (frm["strUserPwd"] == frm["strUserRePwd"] && EmployeeRegistration.strPassword!= frm["strUserRePwd"])
                    {
                        EmployeeRegistration.strPassword = frm["strUserPwd"];
                        obj.Entry(EmployeeRegistration).State = EntityState.Modified;
                        obj.SaveChanges();
                        //return RedirectToAction("Login");
                        ViewBag.Message1 = string.Format("Your Password has been Changed Successfully,Please Login");
                        
                    }
                    else
                    {
                        ViewBag.Message = string.Format("Password and Re-Password does not match.");
                        return View(EmployeeRegistration);
                    }
                   
                }
            }
            catch
            {
                //ViewBag.Message = string.Format("Password should be Minimum 6 Max 20 characters atleast 1 Alphabet, 1 Number and 1 Special Character and avoid space");

            }
            return View();
        }
        #endregion

        #region Forgot Password
        public ActionResult ForgetPassword()
        {
            tbl_mstExEmployeeProfileDetails objProfDetails = new tbl_mstExEmployeeProfileDetails();
            return View(objProfDetails);
        }
        [HttpPost]
        public ActionResult ForgetPassword(tbl_mstExEmployeeProfileDetails tbl_mstExEmployeeProfileDetails, FormCollection frm)
        {
            tbl_mstExEmployeeProfileDetails objEmpProfile = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == tbl_mstExEmployeeProfileDetails.strEmployeeCode && x.strEmail == tbl_mstExEmployeeProfileDetails.strEmail).FirstOrDefault();
            if (objEmpProfile != null)
            {
                objEmpProfile.strPassword = objEmpProfile.strEmployeeCode;
                obj.Entry(objEmpProfile).State = EntityState.Modified;
                obj.SaveChanges();
                ViewBag.Message = string.Format("Please check your Email for Password!");
                ModelState.Clear();
                //ViewBag.Message = string.Format("Data Saved Successfully!");
                Utility.SendEmail(objEmpProfile.strEmail, "Forgot Password", "Dear " + objEmpProfile.strEmployeeName + " , Your  Password is : " + objEmpProfile.strPassword);
                // return RedirectToAction("Login");
                //Utility.SendEmail("hclcprmstest@gmail.com", "Forgot Password", "Dear " + tbl_mstExEmployeeProfileDetails.strEmployeeName + " -  , Your  Password is : " + tbl_mstExEmployeeProfileDetails.strPassword);
                // return RedirectToAction("Login");

            }
            return View();

        }
        #endregion

        public ActionResult Dashboard(string msg )
        {
            int pkId = Convert.ToInt32(Session["Pk_intID"]);
            @ViewBag.Name = Convert.ToString(Session["strName"]);
            @ViewBag.EmployeeCode = Convert.ToString(Session["strEmployeeCode"]);

            if (pkId == 0)
            {
                return RedirectToAction("Login");
            }
            int FinYearId = obj.tbl_mstFinancialYear.Where(x => x.IsActive == true).FirstOrDefault().pk_intFinYearId;
            ViewBag.CheckEmpRegApproval = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.pk_intEmployeeId == pkId && x.IsAdminApproved == true).ToList().Count();
            //ViewBag.CheckEmpInsuranceApproval = obj.tbl_EmployeeInsuranceTransaction.Where(x => x.fk_intEmployeeProfileId == pkId && x.IsAdminApproved == true).ToList().Count();
            ViewBag.CheckEmpInsuranceApproval = obj.tbl_transactions.Where(x => x.fkintEmpProfileId == pkId && x.IsAdminApproved == true && x.SessionId== FinYearId).ToList().Count();
           
            ViewBag.msg = msg;
            return View();
        }

        public ActionResult ExEmployeeRegistrationView()
        {
            int pkId = Convert.ToInt32(Session["Pk_intID"]);
            ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
            if (pkId != 0)
            {
                tbl_mstExEmployeeProfileDetails objProfileDetails = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.pk_intEmployeeId == pkId).FirstOrDefault();
                if (objProfileDetails.strVerify == "Yes")
                {
                    var objEmpBeneficiaryMaster = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.pk_intExEmployeeId == objProfileDetails.fk_intEmpBeneficiaryId).First();
                    ViewBag.strEmployeeCode = objEmpBeneficiaryMaster.strEmployeeCode;
                    //var objOfficeMaster = obj.tbl_mstOfficeMaster.Where(x => x.pk_intOfficeId == objEmpBeneficiaryMaster.fk_OfficeMasterId).FirstOrDefault();
                    ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode", objEmpBeneficiaryMaster.fk_OfficeMasterId);
                    // ViewBag.OfficeCode = objOfficeMaster.strOfficeCode;
                    ViewBag.strBeneficiaryName = objEmpBeneficiaryMaster.strBeneficiaryName;
                    ViewBag.strRelation = objEmpBeneficiaryMaster.strRelation;
                    ViewBag.strSex = objEmpBeneficiaryMaster.strSex;
                    ViewBag.dtDOB = Convert.ToString(objEmpBeneficiaryMaster.dtDOB);
                    ViewBag.dtRetirementDate = Convert.ToString(objEmpBeneficiaryMaster.dtRetirementDate);
                    ViewBag.intAge = Convert.ToString(objEmpBeneficiaryMaster.intAge);
                    ViewBag.dtAsOnDate = Convert.ToString(objEmpBeneficiaryMaster.dtAsOnDate);
                    var objfk_AgeBand = obj.tbl_mstAgeBand.Where(x => x.pk_AgeBand == objEmpBeneficiaryMaster.fk_intAgeBand).FirstOrDefault();
                    ViewBag.strAgeBand_Self = objfk_AgeBand.strAgeBand;
                    ViewBag.strEmail = objEmpBeneficiaryMaster.strEmail;
                    ViewBag.strMobile = objEmpBeneficiaryMaster.strMobile;
                    ViewBag.strExEmployeeGrade = objEmpBeneficiaryMaster.strExEmployeeGrade;

                    //Spouse
                    var objSpBeneficiaryMaster = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.pk_intExEmployeeId == objProfileDetails.fk_intSpBeneficiaryId).First();
                    ViewBag.strBeneficiaryName_Spouse = objSpBeneficiaryMaster.strBeneficiaryName;
                    ViewBag.strRelation_Spouse = objSpBeneficiaryMaster.strRelation;
                    ViewBag.strSex_Spouse = objSpBeneficiaryMaster.strSex;
                    ViewBag.dtDOB_Spouse = Convert.ToString(objSpBeneficiaryMaster.dtDOB);
                    ViewBag.intAge_Spouse = Convert.ToString(objSpBeneficiaryMaster.intAge);
                    ViewBag.dtAsOnDate_Spouse = Convert.ToString(objSpBeneficiaryMaster.dtAsOnDate);
                    var objfk_AgeBandSp = obj.tbl_mstAgeBand.Where(x => x.pk_AgeBand == objSpBeneficiaryMaster.fk_intAgeBand).FirstOrDefault();
                    ViewBag.strAgeBand_Spouse = objfk_AgeBandSp.strAgeBand;
                    ViewBag.strEmail_Spouse = objSpBeneficiaryMaster.strEmail;
                    ViewBag.strMobile_Spouse = objSpBeneficiaryMaster.strMobile;
                    return View(objProfileDetails);
                }
                else
                {
                    ViewBag.Message = "Your Account is Not Verified";
                }
                return View();
            }
            return RedirectToAction("Login");
        }


        //Restricted to Direct Access & URL Access
        [HCLExEmployee.RouteConfig.NoDirectAccess]
        //Restricted to Direct Access & URL Access

        public ActionResult ExEmployeeRegistration()
        {

            //ReCaptcha
            ReCaptcha();
            //ReCaptcha

            int pkId = Convert.ToInt32(Session["Pk_intID"]);
             ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
            ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade");
            ViewBag.RegDate = current.Date.ToShortDateString();
            ViewBag.strPremiumStatus = new SelectList(new[]
                {
                  new SelectListItem{Text ="Both Self and Spouse" ,Value ="Both Self and Spouse"},
                  new SelectListItem{Text ="Single Premium( Self Only)" ,Value ="Single Premium( Self Only)"},
                  new SelectListItem{Text ="Single Premium( Spouse Only)" ,Value ="Single Premium( Spouse Only)"}
                  }, "Value", "Text");
            ViewBag.intYearOfRetirement = new SelectList(Enumerable.Range(DateTime.Today.Year -20, DateTime.Today.Year).Select(x =>
          new SelectListItem()
          {
              Text = x.ToString(),
              Value = x.ToString()
          }), "Value", "Text");

            ViewBag.intYearOfSeparation = new SelectList(Enumerable.Range(DateTime.Today.Year - 40, DateTime.Today.Year).Select(x =>
           new SelectListItem()
           {
               Text = x.ToString(),
               Value = x.ToString()
           }), "Value", "Text");

            // ViewBag.fk_intAgeBand = new SelectList(obj.tbl_mstAgeBand.ToList(), "pk_AgeBand", "strAgeBand");
            //ViewBag.fk_intAgeBand_Spouse = new SelectList(obj.tbl_mstAgeBand.ToList(), "pk_AgeBand", "strAgeBand");

            tbl_mstExEmployeeProfileDetails objProfileDetails = new tbl_mstExEmployeeProfileDetails();
            if (pkId != 0)
            {
                objProfileDetails = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.pk_intEmployeeId == pkId).FirstOrDefault();
                                
                ViewBag.strEmployeeCode = objProfileDetails.strEmployeeCode;
                ViewBag.IsAdminApproved = objProfileDetails.IsAdminApproved;
                ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode", objProfileDetails.fk_intOfficeMasterId);
                ViewBag.strPremiumStatus = new SelectList(new []
                {
                  new SelectListItem{Text ="Both Self and Spouse" ,Value ="Both Self and Spouse"},
                  new SelectListItem{Text ="Single Premium( Self Only)" ,Value ="Single Premium( Self Only)"},
                  new SelectListItem{Text ="Single Premium( Spouse Only)" ,Value ="Single Premium( Spouse Only)"}
                  }, "Value", "Text", objProfileDetails.strPremiumStatus);

                ViewBag.intYearOfRetirement = new SelectList(Enumerable.Range(DateTime.Today.Year - 20, DateTime.Today.Year).Select(x =>
                  new SelectListItem()
                  {
                      Text = x.ToString(),
                      Value = x.ToString()
                  }), "Value", "Text", objProfileDetails.intYearOfRetirement);

        if(objProfileDetails.intYearOfSeparation!=0 && objProfileDetails.intYearOfSeparation!=null)
                { 
                ViewBag.intYearOfSeparation = new SelectList(Enumerable.Range(DateTime.Today.Year - 40, DateTime.Today.Year).Select(x =>

            new SelectListItem()
            {
                Text = x.ToString(),
                Value = x.ToString()
            }), "Value", "Text", objProfileDetails.intYearOfSeparation);

                }

                //ExEmployee
                var objEmpBeneficiaryMaster = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.pk_intExEmployeeId == objProfileDetails.fk_intEmpBeneficiaryId).FirstOrDefault();
                if(objEmpBeneficiaryMaster!= null)
                { 
                // ViewBag.OfficeCode = objOfficeMaster.strOfficeCode;
                ViewBag.strBeneficiaryName = objEmpBeneficiaryMaster.strBeneficiaryName;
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
                //ViewBag.strExEmployeeGrade = objEmpBeneficiaryMaster.strExEmployeeGrade;
                    if (objEmpBeneficiaryMaster.fk_intEmpGradeId != null)
                    { 
                    ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade", objEmpBeneficiaryMaster.fk_intEmpGradeId);
                    }
                }

                //Spouse
                var objSpBeneficiaryMaster = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.pk_intExEmployeeId == objProfileDetails.fk_intSpBeneficiaryId).FirstOrDefault();
                if (objSpBeneficiaryMaster != null)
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
                    ViewBag.strFileUploadDeathCertificateofSpouse = objProfileDetails.strFileUploadDeathCertificateofSpouse;
                    ViewBag.strFileUploadAadharNoBeneficiary = objProfileDetails.strFileUploadAadharNoBeneficiary;
                    ViewBag.strFileUploadImageBeneficiary = objProfileDetails.strFileUploadImageBeneficiary;
                    ViewBag.strFileUploadPANNoBeneficiary = objProfileDetails.strFileUploadPANNoBeneficiary;

                    ViewBag.strLastDesignation = objSpBeneficiaryMaster.strLastDesignation;
                    //ViewBag.strExEmployeeGrade = objEmpBeneficiaryMaster.strExEmployeeGrade;
                    if (objSpBeneficiaryMaster.fk_intEmpGradeId != null)
                    {
                        ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade", objSpBeneficiaryMaster.fk_intEmpGradeId);
                    }
                    
                }

                ViewBag.RegDate = objProfileDetails.dtEntryDate.Value.ToShortDateString();
                ViewBag.IsAdminApproved = objProfileDetails.IsAdminApproved;
                ViewBag.strVerify = objProfileDetails.strVerify;
                ViewBag.dtPaymentOptDate = objProfileDetails.dtPaymentOptDate.Value.ToShortDateString();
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
            return View(objProfileDetails);
        }

        [HttpPost]
        public ActionResult ExEmployeeRegistration(tbl_mstExEmployeeProfileDetails tbl_mstExEmployeeProfileDetails, FormCollection frm,
            HttpPostedFileBase strFileUploadservicecertificate, HttpPostedFileBase strFileUploadLifeCertificate,
            HttpPostedFileBase strFileUploadLifeCertificateBeneficiary, HttpPostedFileBase strFileUploadDeathCertificateofEmployee,
            HttpPostedFileBase strFileUploadDeathCertificateofSpouse, HttpPostedFileBase strFileUploadPANNoEmployee,
            HttpPostedFileBase strFileUploadPANNoBeneficiary, HttpPostedFileBase strFileUploadAadharNoEmployee,
            HttpPostedFileBase strFileUploadAadharNoBeneficiary, HttpPostedFileBase strFileUploadImageEmployee,
            HttpPostedFileBase strFileUploadImageBeneficiary, HttpPostedFileBase strFileUploadCancelledCheque, 
            HttpPostedFileBase strFileUploadECSMandate)
            
        {
            int pkId = Convert.ToInt32(Session["Pk_intID"]);
              string strEmpCode = Convert.ToString(Session["strEmployeeCode"]);
            //ReCaptcha                                       //To Block Mail Id
            if ((Session["ans"].ToString() != frm["answer"]) || tbl_mstExEmployeeProfileDetails.strEmail == "red@msn.com")
            {                                                  //To Block Mail Id
                ViewBag.Message = string.Format("Wrong Captcha Answer.");
                return View();
            }
            //ReCaptcha
            ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode");
            ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade");
            //var objDuplicate = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == tbl_mstExEmployeeProfileDetails.strEmployeeCode && (x.strPassword == null || x.strVerify == null));
            var objExEmployeeProfileDetails = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == strEmpCode) ;
            var objDuplicate = objExEmployeeProfileDetails.Where(x => x.strPassword == null && x.strVerify == null);
                 
             int checkDuplicate = objDuplicate.Count();
             if (checkDuplicate > 0 )
            
            {
                ViewBag.Message2 = "Already Registration Done, Please Verify and Login";
                return RedirectToAction("Verification/" + objDuplicate.FirstOrDefault().pk_intEmployeeId);
                
            }
            string EmpCode = frm["strEmployeeCode"];
            string EmpDesignation = frm["strLastDesignation"];
            string Relation = frm["strRelation"];
            string RelationSp = frm["strRelation_Spouse"];

            //Self Age
            if(Relation =="Self")
            { 
                var EmpAgeBand = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == EmpCode && x.strRelation == Relation).FirstOrDefault().fk_intAgeBand; 
            }
            
            //Spouse Age
            if(Relation =="Spouse")
            { 
            var EmpAgeBandSp = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == EmpCode && x.strRelation == RelationSp).FirstOrDefault().fk_intAgeBand;
            }
            if(frm["fk_OfficeMasterId"]!="")
            { 
            ViewBag.fk_OfficeMasterId = new SelectList(obj.tbl_mstOfficeMaster.Where(x => x.IsActive == true).ToList(), "pk_intOfficeId", "strOfficeCode", frm["fk_OfficeMasterId"]);
            }
            if (frm["fk_intEmpGradeId"] != "")
            {
                ViewBag.fk_intEmpGradeId = new SelectList(obj.tbl_mstExEmployeeGrade.ToList(), "pk_intEmpGradeId", "strGrade", frm["fk_intEmpGradeId"]);
            }
            ViewBag.RegDate = current.Date.ToString();
            ViewBag.strPremiumStatus = new SelectList(new[]
                {
                  new SelectListItem{Text ="Both Self and Spouse" ,Value ="Both Self and Spouse"},
                  new SelectListItem{Text ="Single Premium( Self Only)" ,Value ="Single Premium( Self Only)"},
                  new SelectListItem{Text ="Single Premium( Spouse Only)" ,Value ="Single Premium( Spouse Only)"}
                  }, "Value", "Text",frm["strPremiumStatus"]);
            ViewBag.intYearOfRetirement = new SelectList(Enumerable.Range(DateTime.Today.Year-20, DateTime.Today.Year).Select(x =>
              new SelectListItem()
              {
                  Text = x.ToString(),
                  Value = x.ToString()
              }), "Value", "Text",frm["intYearOfRetirement"]);


            ViewBag.intYearOfSeparation = new SelectList(Enumerable.Range(DateTime.Today.Year - 20, DateTime.Today.Year).Select(x =>
                 new SelectListItem()
                 {
                     Text = x.ToString(),
                     Value = x.ToString()
                 }), "Value", "Text");


            if (frm["intYearOfSeparation"] != "" && frm["intYearOfSeparation"] != null)
            {
                ViewBag.intYearOfSeparation = new SelectList(Enumerable.Range(DateTime.Today.Year - 20, DateTime.Today.Year).Select(x =>
           
              new SelectListItem()
              {
                  Text = x.ToString(),
                  Value = x.ToString()
              }), "Value", "Text", frm["intYearOfSeparation"]);
            }


            if (ModelState.IsValid)
            {
                //captcha
                if (Session["ans"].ToString() != frm["answer"])
                {
                    ViewBag.Message = string.Format("Wrong answer.");
                }
                //captcha

                //Add
                if (pkId == 0)
                {
                    tbl_mstExEmployeeProfileDetails.strEmailOTP = Utility.GenerateAlphaNumericOTP(6);
                    tbl_mstExEmployeeProfileDetails.IsActive = true;
                    var objEmpMaster = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == EmpCode).ToList();

                    int fk_intEmpBeneficiaryId = 0;
                    int fk_intSpBeneficiaryId = 0;
                    int pkId_Employee;
                    string EmailEmp="";
                    string EmailSp="";
                    if (Convert.ToString(frm["strPremiumStatus"]) == "Both Self and Spouse" || Convert.ToString(frm["strPremiumStatus"]) == "Single Premium( Self Only)")
                    {
                        foreach (var objEmp in objEmpMaster.Where(x => x.strRelation == "Self"))
                        {
                            pkId_Employee = objEmp.pk_intExEmployeeId;
                            if (frm["strEmail"] != "")
                            {
                                EmailEmp = frm["strEmail"].ToString().Split(',')[0];
                            }
                            objEmp.strEmail = EmailEmp;
                            if (frm["strEmail"] != "")
                            {
                                objEmp.strMobile = frm["strMobile"];
                            }
                            objEmp.strLastDesignation = frm["strLastDesignation"];
                            fk_intEmpBeneficiaryId = objEmp.pk_intExEmployeeId;                            
                            objEmp.fk_OfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                            objEmp.fk_intEmpGradeId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                            int fkId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                            objEmp.strLastDesignation = frm["strLastDesignation"];
                            objEmp.strExEmployeeGrade = obj.tbl_mstExEmployeeGrade.Where(x => x.pk_intEmpGradeId == fkId).FirstOrDefault().strGrade;
                            //objEmp.IsActive = true;
                            objEmp.dtUpdatedate = current;
                            obj.Entry(objEmp).State = EntityState.Modified;
                            obj.SaveChanges();

                        }
                    }

                    if (Convert.ToString(frm["strPremiumStatus"]) == "Both Self and Spouse" || Convert.ToString(frm["strPremiumStatus"]) == "Single Premium( Spouse Only)")
                    {
                       var ExEmployee = objEmpMaster.Where(x => x.strRelation == "Self").FirstOrDefault();
                        foreach (var objEmp in objEmpMaster.Where(x => x.strRelation == "Spouse"))
                        {
                            if (frm["strEmail_Spouse"] != "")
                            {
                                EmailSp = frm["strEmail_Spouse"].ToString().Split(',')[0];
                            }
                            ViewBag.strEmail_Spouse = EmailSp;
                            objEmp.strEmail = EmailSp;
                            if (frm["strMobile_Spouse"] != "")
                            {
                                objEmp.strMobile = frm["strMobile_Spouse"];
                            }

                            fk_intEmpBeneficiaryId = ExEmployee.pk_intExEmployeeId;
                           fk_intSpBeneficiaryId = objEmp.pk_intExEmployeeId;
                            objEmp.fk_OfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                            objEmp.fk_intEmpGradeId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                            int fkId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                            objEmp.strLastDesignation = frm["strLastDesignation"];
                            objEmp.strExEmployeeGrade = obj.tbl_mstExEmployeeGrade.Where(x => x.pk_intEmpGradeId == fkId).FirstOrDefault().strGrade;
                            objEmp.dtUpdatedate = current;
                            //objEmp.IsActive = true;
                            obj.Entry(objEmp).State = EntityState.Modified;
                            obj.SaveChanges();
                        }
                    }
                    if (strFileUploadservicecertificate != null)
                    {
                        var MineTypeforImage = Utility.getMimeFromFile(strFileUploadservicecertificate);

                        if (MineTypeforImage == "YES")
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
                            tbl_mstExEmployeeProfileDetails.IsEmployeeExpired = true;
                            tbl_mstExEmployeeProfileDetails.strFileUploadLifeCertificate = null;
                        }
                        else
                        {
                            ViewBag.Message = "Invalid file extension or size!";
                        }
                    }
                    //else
                    //{
                    //    tbl_mstExEmployeeProfileDetails.IsEmployeeExpired = false;
                    //}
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
                            tbl_mstExEmployeeProfileDetails.IsSpouseExpired = true;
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


                   
                    
                    tbl_mstExEmployeeProfileDetails.fk_intOfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);        
                    
                    tbl_mstExEmployeeProfileDetails.intYearOfRetirement = Convert.ToInt32(frm["intYearOfRetirement"]);
                    if(frm["intYearOfSeparation"] !="" && frm["intYearOfSeparation"] != null)
                    { 
                        tbl_mstExEmployeeProfileDetails.intYearOfSeparation = Convert.ToInt32(frm["intYearOfSeparation"]);
                        tbl_mstExEmployeeProfileDetails.IsSeparated = true;
                    }
                    else
                    {
                        tbl_mstExEmployeeProfileDetails.IsSeparated = false;
                    }

                    tbl_mstExEmployeeProfileDetails.strEmployeeName = Convert.ToString(frm["strBeneficiaryName"]);                    
                    tbl_mstExEmployeeProfileDetails.fk_intEmpBeneficiaryId = fk_intEmpBeneficiaryId;

                    //Spouse
                    if (Convert.ToString(frm["strPremiumStatus"]) == "Both Self and Spouse" || Convert.ToString(frm["strPremiumStatus"])== "Single Premium( Spouse Only)")
                    {
                        
                        tbl_mstExEmployeeProfileDetails.strSpouseName = Convert.ToString(frm["strBeneficiaryName_Spouse"]);
                        tbl_mstExEmployeeProfileDetails.fk_intSpBeneficiaryId = fk_intSpBeneficiaryId;
                        tbl_mstExEmployeeProfileDetails.fk_intEmpBeneficiaryId = fk_intEmpBeneficiaryId;


                    }
                    if (Convert.ToString(frm["strPremiumStatus"]) == "Single Premium( Spouse Only)")
                    {
                        tbl_mstExEmployeeProfileDetails.strEmail = EmailSp;
                        tbl_mstExEmployeeProfileDetails.strMobile = frm["strMobile_Spouse"];
                    }


                    tbl_mstExEmployeeProfileDetails.dtEntryDate = current;
                    obj.tbl_mstExEmployeeProfileDetails.Add(tbl_mstExEmployeeProfileDetails);
                    obj.SaveChanges();
                    ViewBag.Message = string.Format("Registration is successful. Please check your email for verification code!");
                    ModelState.Clear();
                    //ViewBag.Message = string.Format("Data Saved Successfully!");
                    //Utility.SendEmail(tbl_mstExEmployeeProfileDetails.strEmail, "Email Verification", "Your Email Verification Number is : " + tbl_mstExEmployeeProfileDetails.strEmailOTP);
                    //Utility.SendEmail("Hclcprmstest@gmail.com", "Email Verification", "Dear " + tbl_mstExEmployeeProfileDetails.strEmployeeName + " , Your Email Verification Number is : " + tbl_mstExEmployeeProfileDetails.strEmailOTP);

                    if(Convert.ToString(frm["strPremiumStatus"]) == "Single Premium( Spouse Only)")
                    {
                        Utility.SendEmail(tbl_mstExEmployeeProfileDetails.strEmail, "Email Verification", "Dear " + tbl_mstExEmployeeProfileDetails.strSpouseName + " , Your Email Verification Number is : " + tbl_mstExEmployeeProfileDetails.strEmailOTP);
                        return RedirectToAction("Verification/" + tbl_mstExEmployeeProfileDetails.pk_intEmployeeId);

                    }
                    else { 
                    Utility.SendEmail(tbl_mstExEmployeeProfileDetails.strEmail, "Email Verification", "Dear " + tbl_mstExEmployeeProfileDetails.strEmployeeName + " , Your Email Verification Number is : " + tbl_mstExEmployeeProfileDetails.strEmailOTP);
                    return RedirectToAction("Verification/" + tbl_mstExEmployeeProfileDetails.pk_intEmployeeId);
                    }

                }
                //Edit
                else
                {
                    var objEmpMaster = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == strEmpCode).ToList();
                    int fk_intEmpBeneficiaryId = 0;
                    int fk_intSpBeneficiaryId = 0;
                    int pkId_Employee;
                    string EmailEmp="";
                    string EmailSp = "";
                    if (objExEmployeeProfileDetails.FirstOrDefault().strPremiumStatus == "Both Self and Spouse" || objExEmployeeProfileDetails.FirstOrDefault().strPremiumStatus == "Single Premium( Self Only)")
                    { 
                        foreach (var objEmp in objEmpMaster.Where(x => x.strRelation == "Self"))
                    {
                        pkId_Employee = objEmp.pk_intExEmployeeId;
                        if(!string.IsNullOrEmpty( frm["strEmail"] ))
                        { 
                        EmailEmp = frm["strEmail"].ToString().Split(',')[0];
                        }
                        objEmp.strEmail = EmailEmp;
                        if(!string.IsNullOrEmpty(frm["strMobile"] ))
                        { 
                        objEmp.strMobile = frm["strMobile"];
                        }
                        fk_intEmpBeneficiaryId = objEmp.pk_intExEmployeeId;
                       // objEmp.fk_OfficeMasterId = objEmp.fk_OfficeMasterId;                        
                       // objEmp.fk_intEmpGradeId = objEmp.fk_intEmpGradeId;
                       // int fkId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                        //objEmp.strExEmployeeGrade = obj.tbl_mstExEmployeeGrade.Where(x => x.pk_intEmpGradeId == fkId).FirstOrDefault().strGrade;
                       // objEmp.strLastDesignation = frm["strLastDesignation"];
                       

                        objEmp.dtUpdatedate = current;
                        obj.Entry(objEmp).State = EntityState.Modified;
                        obj.SaveChanges();

                    }
                    }
                    if (objExEmployeeProfileDetails.FirstOrDefault().strPremiumStatus == "Both Self and Spouse" || objExEmployeeProfileDetails.FirstOrDefault().strPremiumStatus == "Single Premium( Spouse Only)")
                    {
                        fk_intEmpBeneficiaryId = objEmpMaster.Where(x => x.strRelation == "Self").FirstOrDefault().pk_intExEmployeeId;

                        foreach (var objEmp in objEmpMaster.Where(x => x.strRelation == "Spouse"))
                    {

                        if (!string.IsNullOrEmpty(frm["strEmail_Spouse"]))
                        {
                            EmailSp = frm["strEmail_Spouse"].ToString().Split(',')[0];
                        }
                            
                        objEmp.strEmail = EmailSp;
                        if (!string.IsNullOrEmpty(frm["strMobile_Spouse"] ))
                        {
                            objEmp.strMobile = frm["strMobile_Spouse"];
                        }
                            
                        fk_intSpBeneficiaryId = objEmp.pk_intExEmployeeId;
                        //objEmp.fk_OfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                       // objEmp.fk_intEmpGradeId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                       // int fkId = Convert.ToInt32(frm["fk_intEmpGradeId"]);
                       // objEmp.strExEmployeeGrade = obj.tbl_mstExEmployeeGrade.Where(x => x.pk_intEmpGradeId == fkId).FirstOrDefault().strGrade;
                       // objEmp.strLastDesignation = frm["strLastDesignation"];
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
                    if (tbl_mstExEmployeeProfileDetails.strFileUploadDeathCertificateofSpouse != null)
                    { tbl_mstExEmployeeProfileDetails.IsSpouseExpired = true; }
                    tbl_mstExEmployeeProfileDetails.fk_intOfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                    tbl_mstExEmployeeProfileDetails.strEmployeeName = Convert.ToString(frm["strBeneficiaryName"]);
                    tbl_mstExEmployeeProfileDetails.strSpouseName = Convert.ToString(frm["strBeneficiaryName_Spouse"]);
                    tbl_mstExEmployeeProfileDetails.fk_intEmpBeneficiaryId = fk_intEmpBeneficiaryId;
                    tbl_mstExEmployeeProfileDetails.fk_intSpBeneficiaryId = fk_intSpBeneficiaryId;
                   if(tbl_mstExEmployeeProfileDetails.IsEmployeeExpired== true)
                    {
                        tbl_mstExEmployeeProfileDetails.IsEmployeeExpired = true;
                    }
                    else
                    {
                        tbl_mstExEmployeeProfileDetails.IsEmployeeExpired = false;
                    }


                    tbl_mstExEmployeeProfileDetails.fk_intOfficeMasterId = Convert.ToInt32(frm["fk_OfficeMasterId"]);
                    tbl_mstExEmployeeProfileDetails.intYearOfRetirement = Convert.ToInt32(frm["intYearOfRetirement"]);
                    if (frm["intYearOfSeparation"] != "" && frm["intYearOfSeparation"] != null)
                    {
                        tbl_mstExEmployeeProfileDetails.intYearOfSeparation = Convert.ToInt32(frm["intYearOfSeparation"]);
                        tbl_mstExEmployeeProfileDetails.IsSeparated = true;
                    }
                    else
                    {
                        tbl_mstExEmployeeProfileDetails.IsSeparated = false;
                    }

                    tbl_mstExEmployeeProfileDetails.strEmployeeName = Convert.ToString(frm["strBeneficiaryName"]);
                    tbl_mstExEmployeeProfileDetails.fk_intEmpBeneficiaryId = fk_intEmpBeneficiaryId;

                    //Spouse
                    if (Convert.ToString(frm["strPremiumStatus"]) == "Both Self and Spouse" || Convert.ToString(frm["strPremiumStatus"]) == "Single Premium( Spouse Only)")
                    {

                        tbl_mstExEmployeeProfileDetails.strSpouseName = Convert.ToString(frm["strBeneficiaryName_Spouse"]);
                        tbl_mstExEmployeeProfileDetails.fk_intSpBeneficiaryId = fk_intSpBeneficiaryId;
                        tbl_mstExEmployeeProfileDetails.fk_intEmpBeneficiaryId        =fk_intEmpBeneficiaryId;

                    }
                    if (Convert.ToString(frm["strPremiumStatus"]) == "Single Premium( Spouse Only)")
                    {
                        tbl_mstExEmployeeProfileDetails.strEmail = EmailSp;
                        tbl_mstExEmployeeProfileDetails.strMobile = frm["strMobile_Spouse"];
                    }
                    tbl_mstExEmployeeProfileDetails.dtUpdateDate = current;

                    obj.Entry(tbl_mstExEmployeeProfileDetails).State = EntityState.Modified;
                    obj.SaveChanges();

                    ViewBag.Message = string.Format("Data Saved Successfully");
                }

                //string EmpCode = frm["strEmployeeCode"];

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
                ViewBag.Message = string.Format("Data Saved Successfully!");
                //return View(tbl_mstExEmployeeProfileDetails);

                //ReCaptcha
                ReCaptcha();
                //ReCaptcha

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


        [HttpPost]
        public ActionResult ExEmployeeDetailsbyEmpCode(string strEmployeeCode)
        {
            EmployeeMasterViewModel empViewModel = new EmployeeMasterViewModel();
            var EmployeeDetailsVM = new List<EmployeeMasterViewModel>();
            // var EmployeeDetails = new List<ExEmployee_Beneficiary>();
            var objEmployeeProfile = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == strEmployeeCode && x.IsActive == true);
            if (objEmployeeProfile.Count() > 0)
            {
                if (objEmployeeProfile.Where(x => x.strEmployeeCode == strEmployeeCode && x.strPassword != null && x.strVerify != null).Count() > 0)
                {
                    return Json(new { Data = "Employee Code Already Exists, Please Login" }, JsonRequestBehavior.AllowGet);
                }
                else if (objEmployeeProfile.Where(x => x.strEmployeeCode == strEmployeeCode && x.strPassword == null && x.strVerify == null).Count() > 0)
                {
                    int id = objEmployeeProfile.Where(x => x.strEmployeeCode == strEmployeeCode && x.strPassword == null && x.strVerify == null).FirstOrDefault().pk_intEmployeeId;

                    return Json(new { Data = id }, JsonRequestBehavior.AllowGet);
                }
            }
            //if (objEmployeeProfile.Count() > 0 )
            //{
            //    return RedirectToAction("Verification/" + objEmployeeProfile.FirstOrDefault().pk_intEmployeeId);

            //}
            var objEmployees = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == strEmployeeCode && x.IsActive == true).ToList();
            if (objEmployees.Count != 0)
            {
                //int OfficeId = objEmployee.fk_LastOfficeId;
                foreach (var objEmployee in objEmployees)
                {
                    if (objEmployee.strRelation == "Self")
                    {
                        string LastOfficeCode = "";
                        var objLastOffice = obj.tbl_mstOfficeMaster.Where(x => x.pk_intOfficeId == objEmployee.fk_OfficeMasterId).FirstOrDefault();
                        if (objLastOffice != null)
                        {
                            LastOfficeCode = objLastOffice.strOfficeCode;
                        }
                        empViewModel.strBeneficiaryName_Self = objEmployee.strBeneficiaryName;
                        empViewModel.strOfficeCode_Self = LastOfficeCode;
                        if (objEmployee.fk_OfficeMasterId.HasValue)
                        {
                            empViewModel.fk_OfficeMasterId_Self = objEmployee.fk_OfficeMasterId.Value;

                        }
                        if (objEmployee.fk_intEmpGradeId.HasValue)
                        {
                            empViewModel.fk_intEmpGradeId = objEmployee.fk_intEmpGradeId.Value;
                        }
                        
                        empViewModel.strExEmployeeGrade_Self = objEmployee.strExEmployeeGrade;
                        empViewModel.strSex_Self = objEmployee.strSex;
                        empViewModel.dtDOB_Self = objEmployee.dtDOB;
                        empViewModel.dtRetirementDate = objEmployee.dtRetirementDate;
                        empViewModel.strRelation_Self = objEmployee.strRelation;
                       // empViewModel.strExEmployeeGrade_Self = objEmployee.strExEmployeeGrade;
                        empViewModel.intAge_Self = objEmployee.intAge;
                        //empViewModel.intAge_Self = CalculateBeneficiaryAge(objEmployee.dtDOB);
                        empViewModel.dtAsOnDate_Self = objEmployee.dtAsOnDate.Value;
                        string Email_Self = objEmployee.strEmail.Split(',')[0];
                        empViewModel.strEmail_Self = Email_Self;
                        empViewModel.strMobile_Self = objEmployee.strMobile;

                        string AgeBandSelf = obj.tbl_mstAgeBand.Where(x => x.pk_AgeBand == objEmployee.fk_intAgeBand).FirstOrDefault().strAgeBand;
                        empViewModel.strAgeBand_Self = AgeBandSelf;


                        //EmployeeDetailsVM.Add(empViewModel);
                    }
                    if (objEmployee.strRelation == "Spouse")
                    {
                        string LastOfficeCode = "";
                        var objLastOffice = obj.tbl_mstOfficeMaster.Where(x => x.pk_intOfficeId == objEmployee.fk_OfficeMasterId).FirstOrDefault();
                        if (objLastOffice != null)
                        {
                            LastOfficeCode = objLastOffice.strOfficeCode;
                        }
                       
                        if (objEmployee.fk_OfficeMasterId.HasValue)
                        {
                            empViewModel.fk_OfficeMasterId_Spouse = objEmployee.fk_OfficeMasterId.Value;

                        }
                        if (objEmployee.fk_intEmpGradeId.HasValue)
                        {
                            empViewModel.fk_intEmpGradeId = objEmployee.fk_intEmpGradeId.Value;
                        }
                        
                      
                       
                        empViewModel.strBeneficiaryName_Spouse = objEmployee.strBeneficiaryName;
                        empViewModel.strOfficeCode_Spouse = LastOfficeCode;
                        empViewModel.strSex_Spouse = objEmployee.strSex;
                        empViewModel.dtDOB_Spouse = objEmployee.dtDOB;
                        empViewModel.strRelation_Spouse = objEmployee.strRelation;
                        empViewModel.strExEmployeeGrade_Spouse = objEmployee.strExEmployeeGrade;
                        empViewModel.intAge_Spouse = objEmployee.intAge;
                        empViewModel.dtAsOnDate_Spouse = objEmployee.dtAsOnDate.Value;
                        
                        string Email_Spouse = objEmployee.strEmail.Split(',')[0];
                        empViewModel.strEmail_Spouse = Email_Spouse;
                        empViewModel.strMobile_Spouse = objEmployee.strMobile;

                        string AgeBandSpouse = obj.tbl_mstAgeBand.Where(x => x.pk_AgeBand == objEmployee.fk_intAgeBand).FirstOrDefault().strAgeBand;
                        empViewModel.strAgeBand_Spouse = AgeBandSpouse;

                       

                        // EmployeeDetailsVM.Add(empViewModel);
                    }
                    //EmployeeDetailsVM.Add(empViewModel);
                }
                EmployeeDetailsVM.Add(empViewModel);
            }
            else EmployeeDetailsVM = null;
            return Json(new { Data = EmployeeDetailsVM }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Verification(int? id)
        {
            //ReCaptcha
            ReCaptcha();
            //ReCaptcha

            var Registration = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.pk_intEmployeeId == id).FirstOrDefault();
            ViewBag.Message1 = "After successful completion of Email Verification , Please Login with you EmployeeCode as UserName and Password";
            return View(Registration);
        }

        [HttpPost]
        public ActionResult Verification(tbl_mstExEmployeeProfileDetails tbl_mstExEmployeeProfileDetails, string strBtn, FormCollection frm)
        {

            //ReCaptcha                                       //To Block Mail Id
            if ((Session["ans"].ToString() != frm["answer"]) || tbl_mstExEmployeeProfileDetails.strEmail == "red@msn.com")
            {                                                  //To Block Mail Id
                ViewBag.Message = string.Format("Wrong Captcha Answer.");
                return View();
            }
            //ReCaptcha

            var Registration = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.pk_intEmployeeId == tbl_mstExEmployeeProfileDetails.pk_intEmployeeId).FirstOrDefault();
            
            //if (ModelState.IsValid)
            //{

            //captcha
            if (Session["ans"].ToString() != frm["answer"])
            {
                ViewBag.Message = string.Format("Wrong answer.");
            }
            //captcha

            if (strBtn == "Resend")
            {
                //ViewBag.Message = string.Format("Registration is Successful. Please check your email message for verification code!(Email OTP)");
                Utility.SendEmail(Registration.strEmail, "Email  Verification","Dear "+ Registration.strEmployeeName + " ,Your Email Verification No : " + Registration.strEmailOTP);
                ViewBag.Message = string.Format("Please check your email message for Verification Code!(Email OTP)");
            }
            else
            {
                string strEmailOTP = frm["strEmailOTPValue"].ToString();
                Registration = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.pk_intEmployeeId == tbl_mstExEmployeeProfileDetails.pk_intEmployeeId && x.strEmailOTP == strEmailOTP).FirstOrDefault();
                if (Registration != null)
                {
                    Registration.strPassword = Registration.strEmployeeCode;
                    Registration.IsActive = true;
                    Registration.strVerify = "Yes";
                    Registration.dtUpdateDate = current;
                    obj.Entry(Registration).State = EntityState.Modified;
                    obj.SaveChanges();
                    ViewBag.Message = "Email Verification completed successfully.Please Login again ";
                    return RedirectToAction("Dashboard");
                }
                else
                {
                    ViewBag.Message = "Invalid Email Verification code!";                 
                    return View(tbl_mstExEmployeeProfileDetails);
                }
            }
            //}
            //string Message = string.Join("; ", ModelState.Values
            //                            .SelectMany(x => x.Errors)
            //                   ExEmployeeInsuranceDetails .Select(x => x.ErrorMessage));

            //ReCaptcha
            ReCaptcha();
            //ReCaptcha

            return View(tbl_mstExEmployeeProfileDetails);
        }
        public ActionResult LifeCertificate()
        {

            int pkId = Convert.ToInt32(Session["Pk_intID"]);
            
           string strEmployeeCode = Convert.ToString(Session["strEmployeeCode"]) ;
            var objEmplyee = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == strEmployeeCode).FirstOrDefault();
            ViewBag.strFileUploadLifeCertificate = objEmplyee.strFileUploadLifeCertificate;
            return View();
        }
        [HttpPost]
        public ActionResult LifeCertificate(FormCollection frm,HttpPostedFileBase strFileUploadLifeCertificate)
        {
            string strEmployeeCode = Convert.ToString(Session["strEmployeeCode"]);
            var objEmplyee = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == strEmployeeCode).FirstOrDefault();
            ViewBag.strFileUploadLifeCertificate = objEmplyee.strFileUploadLifeCertificate;
           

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
                    objEmplyee.strFileUploadLifeCertificate = "~/UploadFile/" + newpath;
                }

                else
                {
                    ViewBag.Message = "Invalid file extension or size!";
                }
                obj.Entry(objEmplyee).State = EntityState.Modified;
                obj.SaveChanges();

                ViewBag.Message = string.Format("Data Saved Successfully");
            }

            return View();
        }
        public ActionResult InsuranceDetails()
        {
            int pkId = Convert.ToInt32(Session["Pk_intID"]);
            if (pkId == 0)
            { 
                return RedirectToAction("Login");
            }
            string EmpCode = Convert.ToString(Session["strEmployeeCode"]);
                       
            //IsActive == true is added date 28/01/2025

           var objEmpInsurance = obj.VW_ExEmployeeBeneficiary.Where(x => x.strEmployeeCode == EmpCode && x.IsActive == true).OrderBy(x=>x.strRelation).ToList();
            //var objEmpInsurance = obj.VW_ExEmployeeBeneficiary.Where(x => x.strEmployeeCode == EmpCode && x.IsActive == true).Select(x=>x.strRelation).Distinct().ToList();
            int intYear = current.Year;
            int YearId = obj.tbl_mstFinancialYear.Where(x => x.IsActive == true ).FirstOrDefault().pk_intFinYearId;

            int countEmp = 0;
            VW_ExEmployeeBeneficiary InsuranceObj = new VW_ExEmployeeBeneficiary();
            //ExEmp
            var objInsuranceEmp = objEmpInsurance.Where(x => x.strRelation == "Self").FirstOrDefault();
            
                if (objInsuranceEmp != null && (objInsuranceEmp.strPremiumStatus == "Single Premium( Self Only)"))
                {
                
                int PremiumValEMP = 0;
                DateTime DOBEmp = objInsuranceEmp.dtDOB.Value;
                //int BeneficiaryPremiumAmount = obj.tbl_mstInsuranceSlab.Where(x=>x.)

                //current.Year
                int AgeEMP = objInsuranceEmp.intAge.Value;
                //int AgeEMP = CalculateBeneficiaryAge(DOBEmp);
                var objAgeBandEmp = obj.tbl_mstAgeBand.Where(x => x.intLowerAge <= AgeEMP && x.intUpperAge >= AgeEMP && x.IsActive == true).FirstOrDefault();
                string AgeBandEMP = objInsuranceEmp.strAgeBand;
                //int AgeBandIdEMP = objAgeBandEmp.pk_AgeBand;
                int AgeBandIdEMP = objInsuranceEmp.fk_intAgeBand.Value;
                ViewBag.AgeEMP = AgeEMP;
                ViewBag.AgeBandEMP = AgeBandEMP;

                //Session["AgeEMP"] = AgeEMP;
                //Session["AgeBandIdEMP"] = AgeBandIdEMP;
                if (objInsuranceEmp.strExEmployeeOld_NewStatus=="Old")
                {
                    PremiumValEMP = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == AgeBandIdEMP && x.fk_FinYearId == YearId && x.IsActive==true).FirstOrDefault().intBeneficiaryFullPremium;
                }
                else
                {
                    PremiumValEMP = FindInsurancePremiumColumnName(objInsuranceEmp.dtPaymentOptDate, AgeBandIdEMP);
                }
                 
                ViewBag.PremiumValEMP = PremiumValEMP;
                Session["PremiumValEMP"] = PremiumValEMP;

               // InsuranceObj = objInsuranceEmp;
               // return View(InsuranceObj);
            }
            
            //Spouse
            var objInsuranceSp = objEmpInsurance.Where(x => x.strRelation == "Spouse").FirstOrDefault();
            //if (objInsuranceSp != null && (objInsuranceSp.strPremiumStatus == "Both Self and Spouse" || objInsuranceSp.strPremiumStatus == "Single Premium( Spouse Only)"))
                if (objInsuranceSp != null && (objInsuranceSp.strPremiumStatus == "Single Premium( Spouse Only)"))
                {
                int PremiumValSP = 0;
                var DOBSP = objInsuranceSp.dtDOB.Value;
                //int AgeSP = CalculateBeneficiaryAge(DOBSP);
                int AgeSP = objInsuranceSp.intAge.Value;
                var objAgeBandSP = obj.tbl_mstAgeBand.Where(x => x.intLowerAge <= AgeSP && x.intUpperAge >= AgeSP).FirstOrDefault();
                //string AgeBandSP = objAgeBandSP.strAgeBand;

                string AgeBandSP = objInsuranceSp.strAgeBand;
               int AgeBandIdSP = objAgeBandSP.pk_AgeBand;
                //int AgeBandIdSP = objInsuranceSp.fk_intAgeBand.Value;
                ViewBag.AgeSP = AgeSP;                
                ViewBag.AgeBandSP = AgeBandSP;

                //Session["AgeSP"] = AgeSP;
                //Session["AgeBandIdSP"] = AgeBandIdSP;

                //IsActive == true is added date 28/01/2025

                if (objInsuranceSp.strExEmployeeOld_NewStatus == "Old")
                {
                    PremiumValSP = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == AgeBandIdSP && x.fk_FinYearId == YearId && x.IsActive==true).FirstOrDefault().intBeneficiaryFullPremium;
                }
                else
                {
                    PremiumValSP = FindInsurancePremiumColumnName(objInsuranceSp.dtPaymentOptDate, AgeBandIdSP);
                }
                ViewBag.PremiumValSP = PremiumValSP;
                Session["PremiumValSP"] = PremiumValSP;

               // InsuranceObj = objInsuranceSp;
               // return View(InsuranceObj);
            }

            /////// BOTH
            /////ExEmp
            //var objInsuranceEmpBoth = objEmpInsurance.Where(x => x.strRelation == "Self").FirstOrDefault();
            List<VW_ExEmployeeBeneficiary> EmpList = new List<VW_ExEmployeeBeneficiary>();
            if (objEmpInsurance.Count != 0 && (objEmpInsurance.FirstOrDefault().strPremiumStatus == "Both Self and Spouse" ))
            {
                int i = 0;
                int CountEmp = 0;
                int CountSp = 0;
                foreach (var objEmp in objEmpInsurance)
                {
                    
                int PremiumValEMP = 0;
                DateTime DOBEmp = objEmp.dtDOB.Value;
              

                //current.Year
                //int AgeEMP = CalculateBeneficiaryAge(DOBEmp);
                int AgeEMP = objEmp.intAge.Value;
               // var objAgeBandEmp = obj.tbl_mstAgeBand.Where(x => x.intLowerAge <= AgeEMP && x.intUpperAge >= AgeEMP && x.IsActive == true).FirstOrDefault();
                string AgeBandEMP = objEmp.strAgeBand;
                int AgeBandIdEMP = objEmp.fk_intAgeBand.Value;
                   

                    //Session["AgeEMP"] = AgeEMP;
                    //Session["AgeBandIdEMP"] = AgeBandIdEMP;
                if (objEmp.strExEmployeeOld_NewStatus == "Old")
                {
                    PremiumValEMP = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == AgeBandIdEMP && x.fk_FinYearId == YearId && x.IsActive == true).FirstOrDefault().intBeneficiaryFullPremium;
                }
                else
                {
                    PremiumValEMP = FindInsurancePremiumColumnName(objEmp.dtPaymentOptDate, AgeBandIdEMP);
                }

                    if (objEmp.strRelation == "Self")
                    {

                        ViewBag.AgeEMP = AgeEMP;
                        ViewBag.AgeBandEMP = AgeBandEMP;
                        ViewBag.PremiumValEMP = PremiumValEMP;
                        Session["PremiumValEMP"] = PremiumValEMP;

                    }
                    if (objEmp.strRelation == "Spouse")
                    {

                        ViewBag.AgeSP = AgeEMP;
                        ViewBag.AgeBandSP = AgeBandEMP;
                        ViewBag.PremiumValSP = PremiumValEMP;
                        Session["PremiumValSP"] = PremiumValEMP;


                    }

                    EmpList.Add(objEmp);
                    ViewBag.EmpListforBoth = EmpList;
                    i++;
                    if (i == 2) break;

                    //ViewBag.PremiumValEMP = PremiumValEMP;
                    Session["PremiumValEMP"] = PremiumValEMP;
                }
                
            }
            
            return View(objEmpInsurance);
        }

        public int FindInsurancePremiumColumnName(DateTime? PaymentOptDate,int AgeBandId)
        {
            int intMonth = PaymentOptDate.Value.Month;
            string MonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(intMonth);

            int intYear = PaymentOptDate.Value.Year;
            int YearId = obj.tbl_mstFinancialYear.Where(x=>x.IsActive  && (x.intStartYear == intYear || x.intEndYear==intYear)).FirstOrDefault().pk_intFinYearId;

            var Columnnames = typeof(VW_ExEmployeeBeneficiary).GetProperties()
                        .Select(property => property.Name)
                        .ToArray();
            string ColName = "";
            int PremiumVal=0;
            foreach (var columnName in Columnnames)
            {
                bool Name = columnName.Contains(MonthName);

                if (Name)
                {
                    ColName = columnName;                   
                    PremiumVal = FindInsuranceDataMonthWise(ColName, YearId, AgeBandId);
                    
                }
            }
            return PremiumVal;
        }
        public int FindInsuranceDataMonthWise(string ColName,int YearId, int AgeBandId)
        {
            int PrimiumAmountToBePaid = 0;            
            string connectionString = ConfigurationManager.ConnectionStrings["HCLExEmployeeEntities"].ToString();
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("spInsurancePremium", connection))
            { 
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter param1 = new SqlParameter();
                SqlParameter param2 = new SqlParameter();
                SqlParameter param3 = new SqlParameter();
                param1.Value = ColName;
                param1.SqlDbType = SqlDbType.NVarChar;
                param1.ParameterName = "@ColumnName";
                cmd.Parameters.Add(param1);

                param2.Value = YearId;
                param2.SqlDbType = SqlDbType.Int;
                param2.ParameterName = "@fk_FinYearId";
                cmd.Parameters.Add(param2);

                param3.Value = AgeBandId;
                param3.SqlDbType = SqlDbType.Int;
                param3.ParameterName = "@fk_AgeBandId";
                cmd.Parameters.Add(param3);

                connection.Open();
                 PrimiumAmountToBePaid =Convert.ToInt32(cmd.ExecuteScalar());
                return PrimiumAmountToBePaid;
            }
            
            
        }



        public ActionResult InsurancePayDetails()
        {
            if (Convert.ToInt32(Session["Pk_intID"]) == 0)
            {
                return RedirectToAction("Login");
            }
            int pkId = Convert.ToInt32(Session["Pk_intID"]);
            string EmpCode = Session["strEmployeeCode"].ToString();
            var objProfileDetails = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.pk_intEmployeeId == pkId).FirstOrDefault();
            int fkEmpId = objProfileDetails.fk_intEmpBeneficiaryId;
            int fkSpId = objProfileDetails.fk_intSpBeneficiaryId;
            //int checkduplicate = obj.tbl_EmployeeInsuranceTransaction.Where(x => x.strEmployeeCode == EmpCode && x.IsPaid == true).Count();
            int intYrpkId = obj.tbl_mstFinancialYear.Where(x => x.IsActive == true).FirstOrDefault().pk_intFinYearId;
            int checkduplicate = obj.tbl_transactions.Where(x => x.strEmpCode == EmpCode && x.strStatus == "success" && x.SessionId==intYrpkId).Count();
            if (checkduplicate == 0)
            {
                ViewBag.PaymentStatus = "Not Paid";
                ViewBag.UserFlag = false;
            }
            else
            {
                ViewBag.PaymentStatus = "Paid";
                ViewBag.UserFlag = true;
            }

            int checkduplicateMsg = obj.tbl_transactions.Where(x => x.strEmpCode == EmpCode && x.strStatus == "success" && x.IsAdminApproved==true && x.SessionId==intYrpkId).Count();
            if (checkduplicateMsg != 0)
            {
                ViewBag.UserFlagMsg = true;
            }

            int checkduplicateMsg1 = obj.tbl_transactions.Where(x => x.strEmpCode == EmpCode && x.strStatus == "success" && x.IsAdminApproved != true && x.SessionId == intYrpkId).Count();
            if (checkduplicateMsg1 != 0)
            {
                ViewBag.UserFlagMsg1 = true;
            }

            int PremiumValEMP = 0;
            int PremiumValSP = 0;
            var objPersonalDetails = obj.VW_ExEmployeeBeneficiary.Where(x => x.strEmployeeCode == EmpCode).OrderBy(x=>x.strRelation).ToList();
            var objPersonalDetailsEmp = obj.VW_ExEmployeeBeneficiary.Where(x => x.strEmployeeCode == EmpCode && x.strRelation == "Self").FirstOrDefault();
          //  if ((objPersonalDetails.Where(x => x.strRelation == "Self").FirstOrDefault().IsEmployeeExpired == false) || (objPersonalDetails.Where(x => x.strRelation == "Self").FirstOrDefault().IsEmployeeExpired == null) || (objPersonalDetails.Where(x => x.strRelation == "Self").FirstOrDefault().IsSeparated == false))
           if(objPersonalDetailsEmp != null && (objPersonalDetailsEmp.strPremiumStatus == "Both Self and Spouse" || objPersonalDetailsEmp.strPremiumStatus == "Single Premium( Self Only)"))
            {
                var DOBEmp = objPersonalDetailsEmp.dtDOB.Value;
              

               // int AgeEMP = CalculateBeneficiaryAge(DOBEmp);
                int AgeEMP = objPersonalDetailsEmp.intAge.Value;
                var objAgeBandEmp = obj.tbl_mstAgeBand.Where(x => x.intLowerAge <= AgeEMP && x.intUpperAge >= AgeEMP && x.IsActive == true).FirstOrDefault();
                string AgeBandEMP = objAgeBandEmp.strAgeBand;
                int AgeBandIdEMP = objAgeBandEmp.pk_AgeBand;
                ViewBag.AgeEMP = AgeEMP;
                ViewBag.AgeBandEMP = AgeBandEMP;

                Session["AgeEMP"] = AgeEMP;
                Session["AgeBandIdEMP"] = AgeBandIdEMP;
                
                PremiumValEMP =Convert.ToInt32(Session["PremiumValEMP"]);

                ViewBag.PremiumofExEmp = PremiumValEMP;
            }
            var objPersonalDetailsSp = obj.VW_ExEmployeeBeneficiary.Where(x => x.strEmployeeCode == EmpCode && x.strRelation == "Spouse").FirstOrDefault();
            //if ((objPersonalDetails.Where(x => x.strRelation == "Spouse").FirstOrDefault().IsEmployeeExpired == false) || (objPersonalDetails.Where(x => x.strRelation == "Spouse").FirstOrDefault().IsEmployeeExpired == null) || (objPersonalDetails.Where(x => x.strRelation == "Spouse").FirstOrDefault().IsSeparated == false))
            if (objPersonalDetailsSp != null && (objPersonalDetailsSp.strPremiumStatus == "Both Self and Spouse" || objPersonalDetailsSp.strPremiumStatus == "Single Premium( Spouse Only)"))
            {
                var DOBSp = objPersonalDetailsSp.dtDOB.Value;


                // int AgeSP = CalculateBeneficiaryAge(DOBSp);
                int AgeSP = objPersonalDetailsSp.intAge.Value;
                var objAgeBandSp = obj.tbl_mstAgeBand.Where(x => x.intLowerAge <= AgeSP && x.intUpperAge >= AgeSP && x.IsActive == true).FirstOrDefault();
                string AgeBandSP = objAgeBandSp.strAgeBand;
                int AgeBandIdSP = objAgeBandSp.pk_AgeBand;
                ViewBag.AgeSP = AgeSP;
                ViewBag.AgeBandSP = AgeBandSP;

                Session["AgeSP"] = AgeSP;
                Session["AgeBandIdSP"] = AgeBandIdSP;
                PremiumValSP = Convert.ToInt32(Session["PremiumValSP"]);

                ViewBag.PremiumofSpouse = PremiumValSP;
            }

            ViewBag.PremiumTotal = (PremiumValEMP + PremiumValSP).ToString();
            Session["PremiumTotal"] = Convert.ToInt32(PremiumValEMP + PremiumValSP);
            //Session["BeneficiaryId"] = id;
            return View(objPersonalDetails);
        }

        

        [HttpPost]
        public ActionResult InsurancePayDetails(VW_ExEmployeeBeneficiary VW_ExEmployeeBeneficiary, FormCollection frm)
        {
            if (Convert.ToInt32(Session["Pk_intID"]) == 0)
            {
                return RedirectToAction("Login");
            }
            int pkId = Convert.ToInt32(Session["Pk_intID"]);
            string EmpCode = Session["strEmployeeCode"].ToString();
            tbl_EmployeeInsuranceTransaction tbl_EmployeeInsuranceTransaction = new Models.tbl_EmployeeInsuranceTransaction();
            // int PkBenficiaryId = Convert.ToInt32(Session["BeneficiaryId"]);
            int PremiumofExEmp = 0;
            int PremiumofSpouse = 0;
            int PremiumTotal = 0;
            var objEmpDetails = obj.VW_ExEmployeeBeneficiary.Where(x => x.strEmployeeCode == EmpCode && x.IsActive == true).OrderBy(x => x.strRelation).ToList();
            var tranDetails = obj.tbl_transactions.Where(x => x.strEmpCode == EmpCode);
            int YrId =  objEmpDetails.FirstOrDefault().fk_FinYearId;
            int checkduplicateobj = tranDetails.Where(x => x.strStatus=="success" && x.SessionId== YrId).Count();

            if (checkduplicateobj == 0)
            {
                ViewBag.PaymentStatus = "Not Paid";
                ViewBag.UserFlag = false;
                var objEMP = objEmpDetails.Where(x => x.strRelation == "Self").FirstOrDefault();
                var objSP = objEmpDetails.Where(x => x.strRelation == "Spouse").FirstOrDefault();

                string firstName = "";
                //For Demo Amount 1
                //string amount = "1";
                //For Demo Amount 1

                //For Proper Amiunt
                string amount =Convert.ToString(Session["PremiumTotal"]);
                //For Proper Amiunt

                string productInfo = "Premium Fee";
                string email = "";
                string phone = "";
                if (objEMP != null && (objEMP.strPremiumStatus == "Both Self and Spouse" || objEMP.strPremiumStatus == "Single Premium( Self Only)"))
                {
                    firstName = objEMP.strEmployeeName;
                    email = objEMP.strEmail;
                    phone = objEMP.strMobile;
                }
                else
                {
                    firstName = objSP.strEmployeeName;
                    email = objSP.strEmail;
                    phone = objSP.strMobile;

                }


                string surl = ConfigurationManager.AppSettings["surlcprms"];
                string furl = ConfigurationManager.AppSettings["furlcprms"];



                string Udf1 = "";
                string Udf2 = "";
                string Udf3 = "";
                string Udf4 = "";
                string Udf5 = "";
               
                if (objEMP != null  && (objEMP.strPremiumStatus == "Both Self and Spouse" || objEMP.strPremiumStatus == "Single Premium( Self Only)"))
                {
                    //Beneficiary Id
                    Udf1 = objEMP.pk_intExEmployeeId.ToString();
                    Udf2 = objEMP.strEmployeeCode.ToString();
                    //Profile details Id
                    Udf3 = objEMP.pk_intEmployeeId.ToString();
                    Udf4 = objEMP.dtDOB.ToString();
                    Udf5 = Convert.ToString(objEMP.strAadharNoEmployee);
                    //To Be Calculated according to age
                    //Udf6 = Convert.ToString(objEMP.fk_InsuranceSlabId);
                }
                else
                {
                    //Beneficiary Id
                    Udf1 = objSP.pk_intExEmployeeId.ToString();
                    Udf2 = objSP.strEmployeeCode.ToString();
                    //Profile details Id
                    Udf3 = objSP.pk_intEmployeeId.ToString();
                    Udf4 = objSP.dtDOB.ToString();
                    Udf5 = Convert.ToString(objSP.strAadharNoBeneficiary);
                    //To Be Calculated according to age
                    //Udf6 = Convert.ToString(objEMP.fk_InsuranceSlabId);

                }

                string udf1 = Udf1;
                string udf2 = Udf2;
                string udf3 = Udf3;
                string udf4 = Udf4;
                string udf5 = Udf5;


                RemotePost myremotepost = new RemotePost();
                 string key = ConfigurationManager.AppSettings["MERCHANT_KEY"];
                string salt = ConfigurationManager.AppSettings["SALT"];
                myremotepost.Url = ConfigurationManager.AppSettings["PAYU_BASE_URL"];

                myremotepost.Add("key", key);
                string txnid = Generatetxnid();
                myremotepost.Add("txnid", txnid);
                myremotepost.Add("amount", amount);
                myremotepost.Add("productinfo", productInfo);
                myremotepost.Add("firstname", firstName);
                myremotepost.Add("phone", phone);
                myremotepost.Add("email", email);

                myremotepost.Add("udf1", udf1);
                myremotepost.Add("udf2", udf2);
                myremotepost.Add("udf3", udf3);
                myremotepost.Add("udf4", udf4);
                myremotepost.Add("udf5", udf5);

                myremotepost.Add("surl", surl);//Change the success url here depending upon the port number of your local system.
                myremotepost.Add("furl", furl);//Change the failure url here depending upon the port number of your local system.

                myremotepost.Add("service_provider", "payu_paisa");

                string hashString = key + "|" + txnid + "|" + amount + "|" + productInfo + "|" + firstName + "|" + email + "|" + udf1 + "|" + udf2 + "|" + udf3 + "|" + udf4 + "|" + udf5 + "||||||" + salt;

                //string ExEmployeeCode = objEmpDetails.FirstOrDefault().strEmployeeCode;
               
                int YearId = obj.tbl_mstFinancialYear.Where(x => x.IsActive == true).FirstOrDefault().pk_intFinYearId;
                //tbl_transactions objtransactions = obj.tbl_transactions.Where(a => a.strEmpCode == EmpCode).FirstOrDefault();

                //if (objtransactions == null)
                //{
                    tbl_transactions objtransactions = new tbl_transactions();
                    objtransactions.strTransactionsId = txnid;
                    objtransactions.fkintEmpBeneficiaryId = Convert.ToInt32(udf1);
                    objtransactions.strEmpCode = udf2;
                    objtransactions.fkintEmpProfileId = Convert.ToInt32(udf3);
                    objtransactions.decHCLAmount = Convert.ToDecimal(amount);
                    objtransactions.dtTransactionsDate = current;
                    objtransactions.SessionId = YearId;

                    obj.tbl_transactions.Add(objtransactions);
                //}
                //else
                //{
                //    objtransactions.strTransactionsId = txnid;
                //    objtransactions.fkintEmpBeneficiaryId = Convert.ToInt32(udf1);
                //    objtransactions.strEmpCode = udf2;
                //    objtransactions.fkintEmpProfileId = Convert.ToInt32(udf3);
                //    objtransactions.decHCLAmount = Convert.ToDecimal(amount);
                //    objtransactions.dtTransactionsDate = current;
                //    objtransactions.SessionId = YearId;
                //    obj.tbl_transactions.Add(objtransactions);
                //}
                obj.SaveChanges();
                string hash = Generatehash512(hashString);
                myremotepost.Add("hash", hash);
                myremotepost.Post();

                //Add record tbl_EmployeeInsuranceTransaction
                //var objTransaction = obj.tbl_transactions.Where(x => x.strEmpCode == udf2).FirstOrDefault();
                //if (objTransaction.strStatus =="success")
                //{
                //    /////
                //    int checkduplicate = tranDetails.Count();
                //    //if (checkduplicate == 0)
                //    //{
                //   // var objEmpDetails = obj.VW_ExEmployeeBeneficiary.Where(x => x.strEmployeeCode == EmpCode && x.IsActive == true).OrderBy(x => x.strRelation).ToList();
                //    foreach (var objDetails in objEmpDetails)
                //        {
                //            //tbl_EmployeeInsuranceTransaction.fk_intExEmployeeBeneficiaryId = PkBenficiaryId;
                //            tbl_EmployeeInsuranceTransaction.fk_intEmployeeProfileId = pkId;
                //            tbl_EmployeeInsuranceTransaction.fk_intOfficeId = objDetails.fk_OfficeMasterId.Value;

                //            tbl_EmployeeInsuranceTransaction.fk_intFinYearId = objDetails.fk_FinYearId;

                //            if (objDetails.strRelation == "Self" && objDetails.IsEmployeeExpired == false && (objDetails.strPremiumStatus == "Both Self and Spouse" || objDetails.strPremiumStatus == "Single Premium( Self Only)"))
                //            {
                //                tbl_EmployeeInsuranceTransaction.intAgeExEmployee = Convert.ToInt32(Session["AgeEMP"]);
                //                tbl_EmployeeInsuranceTransaction.fk_intInsuranceIdEmp = objDetails.fk_InsuranceSlabId.Value;
                //                tbl_EmployeeInsuranceTransaction.fk_AgeBandEmp = Convert.ToInt32(Session["AgeBandIdEMP"]);
                //                PremiumofExEmp = Convert.ToInt32(Session["PremiumValEMP"]);
                //                tbl_EmployeeInsuranceTransaction.intPremiumAmountEmp = PremiumofExEmp;
                //                ViewBag.PremiumofExEmp = PremiumofExEmp;
                //            }
                //            if (objDetails.strRelation == "Spouse" && (objDetails.strPremiumStatus == "Both Self and Spouse" || objDetails.strPremiumStatus == "Single Premium( Spouse Only)"))
                //            {
                //                tbl_EmployeeInsuranceTransaction.intAgeSpouse = Convert.ToInt32(Session["AgeSP"]);
                //                tbl_EmployeeInsuranceTransaction.fk_intInsuranceIdSpouse = objDetails.fk_InsuranceSlabId.Value;
                //                tbl_EmployeeInsuranceTransaction.fk_AgeBandSpouse = Convert.ToInt32(Session["AgeBandIdSP"]);
                //                PremiumofSpouse = Convert.ToInt32(Session["PremiumValSP"]);
                //                tbl_EmployeeInsuranceTransaction.intPremiumAmountSpouse = PremiumofSpouse;
                //                ViewBag.PremiumofSpouse = PremiumofSpouse;
                //            }

                //        }
                //        tbl_EmployeeInsuranceTransaction.intPremiumAmountTotal = PremiumofExEmp + PremiumofSpouse;
                //        tbl_EmployeeInsuranceTransaction.strEmployeeCode = EmpCode;
                //        PremiumTotal = PremiumofExEmp + PremiumofSpouse;
                //        ViewBag.PremiumTotal = PremiumTotal;
                //    //}

                //    tbl_EmployeeInsuranceTransaction.IsPaid = true;
                //    tbl_EmployeeInsuranceTransaction.IsActive = true;
                //    tbl_EmployeeInsuranceTransaction.dtEntryDate = current;
                //    obj.tbl_EmployeeInsuranceTransaction.Add(tbl_EmployeeInsuranceTransaction);
                //    obj.SaveChanges();
                //}
                ModelState.Clear();

            }
            else
            {
                ViewBag.PaymentStatus = "Paid";
                ViewBag.UserFlag = true;
            }
            ViewBag.Message = "Payment Done Successfully";
            return View(objEmpDetails);
            //return RedirectToAction("Dashboard");
        }



        public ActionResult Success()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Success(FormCollection form)
        {
            try
            {

                string[] merc_hash_vars_seq;
                string merc_hash_string = string.Empty;
                string merc_hash = string.Empty;
                string order_id = string.Empty;

                string amount = string.Empty;
                string mihpayid = string.Empty;
                string mode = string.Empty;
                string status = string.Empty;
                string key = string.Empty;
                string Error = string.Empty;
                string PG_TYPE = string.Empty;
                string bank_ref_num = string.Empty;
                string unmappedstatus = string.Empty;
                string payuMoneyId = string.Empty;

                string hash_seq = ConfigurationManager.AppSettings["hashSequence"];



                if (form["status"].ToString() == "success")
                {

                    merc_hash_vars_seq = hash_seq.Split('|');
                    Array.Reverse(merc_hash_vars_seq);
                    merc_hash_string = Request.Form["txnid"] + "|" + ConfigurationManager.AppSettings["SALT"] + "|" + form["status"].ToString();
                    // merc_hash_string = Request.Form["additionalCharges"]+"|"+ConfigurationManager.AppSettings["SALT"] + "|" + Request.Form["status"];

                    foreach (string merc_hash_var in merc_hash_vars_seq)
                    {
                        merc_hash_string += "|";
                        merc_hash_string = merc_hash_string + (form[merc_hash_var] != null ? form[merc_hash_var] : "");

                    }
                    //Response.Write(merc_hash_string);
                    merc_hash = Generatehash512(merc_hash_string).ToLower();


                    order_id = Request.Form["txnid"];
                    amount = Request.Form["amount"];
                    mihpayid = Request.Form["mihpayid"];
                    mode = Request.Form["mode"];
                    status = Request.Form["status"];
                    key = Request.Form["key"];
                    Error = Request.Form["Error"];
                    PG_TYPE = Request.Form["PG_TYPE"];
                    bank_ref_num = Request.Form["bank_ref_num"];
                    unmappedstatus = Request.Form["unmappedstatus"];
                    payuMoneyId = Request.Form["payuMoneyId"];

                    var objtransactions = obj.tbl_transactions.Where(t => t.strTransactionsId == order_id).FirstOrDefault();

                   // var PostDetails = obj.Vw_Applicationdetails.Where(t => t.strApplicationNo == objtransactions.strApplicationNo).FirstOrDefault();


                    ViewBag.Applicant = Request.Form["firstname"];
                    ViewBag.TranId = Request.Form["txnid"];
                    ViewBag.date = objtransactions.dtTransactionsDate;
                    ViewBag.amount = amount;
                    ViewBag.RefNo = bank_ref_num;
                    ViewBag.mode = mode;
                    //ViewBag.post = PostDetails.Postname + " ( " + PostDetails.DisciplineName + " ) ";

                    objtransactions.decPayuAmount = Convert.ToDecimal(amount);
                    objtransactions.strMihPayId = mihpayid;
                    objtransactions.strMode = mode;
                    objtransactions.strStatus = status;
                    objtransactions.strError = Error;
                    objtransactions.strPgType = PG_TYPE;
                    objtransactions.strBankRefNum = bank_ref_num;
                    objtransactions.strUnmappedstatus = unmappedstatus;
                    objtransactions.strPayUMoneyId = payuMoneyId;
                    objtransactions.dtTransactionsDate = current;

                   
                    int YearId = obj.tbl_mstFinancialYear.Where(x => x.IsActive == true).FirstOrDefault().pk_intFinYearId;
                    //start ---added by bhashkar 28/01/2025

                    var objEmpInsurance = obj.VW_ExEmployeeBeneficiary.Where(x => x.strEmployeeCode == objtransactions.strEmpCode && x.IsActive == true).OrderBy(x => x.strRelation).ToList();
                    var PremiumValEMP = 0; var PremiumValSP = 0;
                    var objInsuranceEmp = objEmpInsurance.Where(x => x.strRelation == "Self").FirstOrDefault();

                    DateTime DOBEmp = objInsuranceEmp.dtDOB.Value;
                    //current.Year
                    int AgeEMP = CalculateBeneficiaryAge(DOBEmp);
                    var objAgeBandEmp = obj.tbl_mstAgeBand.Where(x => x.intLowerAge <= AgeEMP && x.intUpperAge >= AgeEMP && x.IsActive == true).FirstOrDefault();
                    string AgeBandEMP = objAgeBandEmp.strAgeBand;
                    int AgeBandIdEMP = objAgeBandEmp.pk_AgeBand;


                    var objInsuranceSp = objEmpInsurance.Where(x => x.strRelation == "Spouse").FirstOrDefault();
                    var DOBSP = objInsuranceSp.dtDOB.Value;
                    int AgeSP = CalculateBeneficiaryAge(DOBSP);

                    var objAgeBandSP = obj.tbl_mstAgeBand.Where(x => x.intLowerAge <= AgeSP && x.intUpperAge >= AgeSP).FirstOrDefault();
                    string AgeBandSP = objAgeBandSP.strAgeBand;
                    int AgeBandIdSP = objAgeBandSP.pk_AgeBand;

                    if (objInsuranceEmp != null && (objInsuranceEmp.strPremiumStatus == "Both Self and Spouse" || objInsuranceEmp.strPremiumStatus == "Single Premium( Self Only)"))
                    {          
                        
                        if (objInsuranceEmp.strExEmployeeOld_NewStatus == "Old")
                        {
                            PremiumValEMP = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == AgeBandIdEMP && x.fk_FinYearId == YearId && x.IsActive==true).FirstOrDefault().intBeneficiaryFullPremium;
                        }
                        else
                        {
                            PremiumValEMP = FindInsurancePremiumColumnName(objInsuranceEmp.dtPaymentOptDate, AgeBandIdEMP);
                        }

                    }
                    //Spouse
                    
                    if (objInsuranceSp != null && (objInsuranceSp.strPremiumStatus == "Both Self and Spouse" || objInsuranceSp.strPremiumStatus == "Single Premium( Spouse Only)"))
                    {
                        
                        if (objInsuranceSp.strExEmployeeOld_NewStatus == "Old")
                        {
                            PremiumValSP = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == AgeBandIdSP && x.fk_FinYearId == YearId && x.IsActive == true).FirstOrDefault().intBeneficiaryFullPremium;
                        }
                        else
                        {
                            PremiumValSP = FindInsurancePremiumColumnName(objInsuranceSp.dtPaymentOptDate, AgeBandIdSP);
                        }
                        
                    }                 

                    if (objInsuranceEmp.strExEmployeeOld_NewStatus == "Old")
                    {
                        PremiumValEMP = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == AgeBandIdEMP && x.fk_FinYearId == YearId).FirstOrDefault().intBeneficiaryFullPremium;
                    }
                    else
                    {
                        PremiumValEMP = FindInsurancePremiumColumnName(objInsuranceEmp.dtPaymentOptDate, AgeBandIdEMP);
                    }

                    
                    if (objInsuranceSp.strExEmployeeOld_NewStatus == "Old")
                    {
                        PremiumValSP = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == AgeBandIdSP && x.fk_FinYearId == YearId && x.IsActive == true).FirstOrDefault().intBeneficiaryFullPremium;
                    }
                    else
                    {
                        PremiumValSP = FindInsurancePremiumColumnName(objInsuranceSp.dtPaymentOptDate, AgeBandIdSP);
                    }

                   objtransactions.EmployeeInsuranceAmount = PremiumValEMP;
                   objtransactions.SpouseInsuranceAmount = PremiumValSP;
                    // end new added 28/01/2025 by bhashkar

                   //  objtransactions.SessionId = obj.tbl_mstFinancialYear.Where(x => x.IsActive == true).FirstOrDefault().pk_intFinYearId;
                    objtransactions.SessionId = YearId;

                    obj.Entry(objtransactions).State = EntityState.Modified;
                    obj.SaveChanges();
                }

            }

            catch (Exception ex)
            {

                Response.Write(ex);
            }


            return View();

        }


        [HttpPost]
        public void Return(FormCollection form)
        {
            try
            {

                string[] merc_hash_vars_seq;
                string merc_hash_string = string.Empty;
                string merc_hash = string.Empty;
                string order_id = string.Empty;
                string hash_seq = "key|txnid|amount|productinfo|firstname|email|udf1|udf2|udf3|udf4|udf5|udf6|udf7|udf8|udf9|udf10";

                if (form["status"].ToString() == "success")
                {

                    merc_hash_vars_seq = hash_seq.Split('|');
                    Array.Reverse(merc_hash_vars_seq);
                    // merc_hash_string = ConfigurationManager.AppSettings["SALT"] + "|" + form["status"].ToString();
                    merc_hash_string = Request.Form["additionalCharges"] + "|" + ConfigurationManager.AppSettings["SALT"] + "|" + Request.Form["status"];

                    foreach (string merc_hash_var in merc_hash_vars_seq)
                    {
                        merc_hash_string += "|";
                        merc_hash_string = merc_hash_string + (form[merc_hash_var] != null ? form[merc_hash_var] : "");

                    }
                    Response.Write(merc_hash_string);
                    merc_hash = Generatehash512(merc_hash_string).ToLower();



                    if (merc_hash != form["hash"])
                    {
                        Response.Write("Hash value did not match");

                    }
                    else
                    {
                        order_id = Request.Form["txnid"];

                        ViewData["Message"] = "Status is successful. Hash value is matched";
                        Response.Write("<br/>Hash value matched");

                        //Hash value did not matched
                    }

                }

                else
                {

                    Response.Write("Hash value did not match");
                    // osc_redirect(osc_href_link(FILENAME_CHECKOUT, 'payment' , 'SSL', null, null,true));

                }
            }

            catch (Exception ex)
            {
                Response.Write("<span style='color:red'>" + ex.Message + "</span>");

            }


        }

        public ActionResult Failed()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Failed(FormCollection form)
        {
            try
            {

                string[] merc_hash_vars_seq;
                string merc_hash_string = string.Empty;
                string merc_hash = string.Empty;
                string order_id = string.Empty;
                string amount = string.Empty;
                string mihpayid = string.Empty;
                string mode = string.Empty;
                string status = string.Empty;
                string key = string.Empty;
                string Error = string.Empty;
                string PG_TYPE = string.Empty;
                string bank_ref_num = string.Empty;
                string unmappedstatus = string.Empty;
                string payuMoneyId = string.Empty;

                string hash_seq = ConfigurationManager.AppSettings["hashSequence"];

                if (form["status"].ToString() != "success")
                {

                    merc_hash_vars_seq = hash_seq.Split('|');
                    Array.Reverse(merc_hash_vars_seq);
                    merc_hash_string = ConfigurationManager.AppSettings["SALT"] + "|" + form["status"].ToString();


                    foreach (string merc_hash_var in merc_hash_vars_seq)
                    {
                        merc_hash_string += "|";
                        merc_hash_string = merc_hash_string + (form[merc_hash_var] != null ? form[merc_hash_var] : "");

                    }
                    Response.Write(merc_hash_string);
                    merc_hash = Generatehash512(merc_hash_string).ToLower();




                    order_id = Request.Form["txnid"];
                    amount = Request.Form["amount"];
                    mihpayid = Request.Form["mihpayid"];
                    mode = Request.Form["mode"];
                    status = Request.Form["status"];
                    key = Request.Form["key"];
                    Error = Request.Form["Error"];
                    PG_TYPE = Request.Form["PG_TYPE"];
                    bank_ref_num = Request.Form["bank_ref_num"];
                    unmappedstatus = Request.Form["unmappedstatus"];
                    payuMoneyId = Request.Form["payuMoneyId"];

                    int intYear = current.Year;
                    int YearId = obj.tbl_mstFinancialYear.Where(x => x.IsActive == true).FirstOrDefault().pk_intFinYearId;

                    var objtransactions = obj.tbl_transactions.Where(t => t.strTransactionsId == order_id).FirstOrDefault();
                    objtransactions.decPayuAmount = Convert.ToDecimal(amount);
                    objtransactions.strMihPayId = mihpayid;
                    objtransactions.strMode = mode;
                    objtransactions.strStatus = status;
                    objtransactions.strError = Error;
                    objtransactions.strPgType = PG_TYPE;
                    objtransactions.strBankRefNum = bank_ref_num;
                    objtransactions.strUnmappedstatus = unmappedstatus;
                    objtransactions.strPayUMoneyId = payuMoneyId;
                    DateTime date = DateTime.UtcNow + TimeSpan.Parse("05:30:00");
                    objtransactions.dtTransactionsDate = date;
                    objtransactions.SessionId = YearId;
                    obj.Entry(objtransactions).State = EntityState.Modified;
                    obj.SaveChanges();
                    ViewData["Message"] = "Status is successful. Hash value is matched";

                    ViewBag.Applicant = Request.Form["firstname"];
                    ViewBag.TranId = Request.Form["txnid"];
                    ViewBag.date = objtransactions.dtTransactionsDate;

                    //Response.Write("<br/>Hash value matched");

                    //Hash value did not matched


                }

                else
                {

                    Response.Write("Hash value did not matched");
                    // osc_redirect(osc_href_link(FILENAME_CHECKOUT, 'payment' , 'SSL', null, null,true));

                }
                ViewBag.status = status;

            }

            catch (Exception ex)
            {
                Response.Write("<span style='color:red'>" + ex.Message + "</span>");

            }

            return View();
        }

        public class RemotePost
        {
            private System.Collections.Specialized.NameValueCollection Inputs = new System.Collections.Specialized.NameValueCollection();


            public string Url = "";
            public string Method = "post";
            public string FormName = "form1";

            public void Add(string name, string value)
            {
                Inputs.Add(name, value);
            }

            public void Post()
            {
                System.Web.HttpContext.Current.Response.Clear();

                System.Web.HttpContext.Current.Response.Write("<html><head>");

                System.Web.HttpContext.Current.Response.Write(string.Format("</head><body onload=\"document.{0}.submit()\">", FormName));
                System.Web.HttpContext.Current.Response.Write(string.Format("<form name=\"{0}\" method=\"{1}\" action=\"{2}\" >", FormName, Method, Url));
                for (int i = 0; i < Inputs.Keys.Count; i++)
                {
                    System.Web.HttpContext.Current.Response.Write(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\">", Inputs.Keys[i], Inputs[Inputs.Keys[i]]));
                }
                System.Web.HttpContext.Current.Response.Write("</form>");
                System.Web.HttpContext.Current.Response.Write("</body></html>");

                System.Web.HttpContext.Current.Response.End();
            }
        }

        //Hash generation Algorithm

        public string Generatehash512(string text)
        {

            byte[] message = Encoding.UTF8.GetBytes(text);

            UnicodeEncoding UE = new UnicodeEncoding();
            byte[] hashValue;
            SHA512Managed hashString = new SHA512Managed();
            string hex = "";
            hashValue = hashString.ComputeHash(message);
            foreach (byte x in hashValue)
            {
                hex += String.Format("{0:x2}", x);
            }
            return hex;

        }

        public string Generatetxnid()
        {

            Random rnd = new Random();
            string strHash = Generatehash512(rnd.ToString() + DateTime.Now);
            string txnid1 = strHash.ToString().Substring(0, 20);

            return txnid1;
        }        

        /// <summary>  
        /// For calculating age  
        /// </summary>  
        /// <param name="Dob">Enter Date of Birth to Calculate the age</param>  
        /// <returns> years</returns>  
        static int CalculateBeneficiaryAge(DateTime Dob)
        {
            int year = DateTime.Now.Year;
            DateTime DateAsOnDate = new DateTime(year, 1, 1);
            //DateTime Now = DateTime.Now;
            int Years = new DateTime(DateAsOnDate.Subtract(Dob).Ticks).Year - 1;
            DateTime PastYearDate = Dob.AddYears(Years);
            int Months = 0;
            for (int i = 1; i <= 12; i++)
            {
                if (PastYearDate.AddMonths(i) == DateAsOnDate)
                {
                    Months = i;
                    break;
                }
                else if (PastYearDate.AddMonths(i) >= DateAsOnDate)
                {
                    Months = i - 1;
                    break;
                }
            }
            //if (Months > 6)
            //{
            //    Years = Years + 1;
            //}
            //int Days = DateAsOnDate.Subtract(PastYearDate.AddMonths(Months)).Days;
            //int Hours = DateAsOnDate.Subtract(PastYearDate).Hours;
            //int Minutes = DateAsOnDate.Subtract(PastYearDate).Minutes;
            //int Seconds = DateAsOnDate.Subtract(PastYearDate).Seconds;
            //return String.Format("Age: {0} Year(s) {1} Month(s) {2} Day(s) {3} Hour(s) {4} Second(s)",
            //Years, Months, Days, Hours, Seconds);
            return Years;
        }
        public ActionResult UpdateAge()
        {
            string EmpCode = Convert.ToString(Session["strEmployeeCode"]);
            var objEmpBeneficiary = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == EmpCode).ToList();
            return View(objEmpBeneficiary);
        }
        [HttpPost]
        public ActionResult UpdateAge(tbl_mstExEmployee_Beneficiary tbl_mstExEmployee_Beneficiary)
        {
            if(Session["Pk_intID"] == null)
            {
                return RedirectToAction("Login");
            }

            int PkEmpProfileId = Convert.ToInt32(Session["Pk_intID"]);
            string EmpName = Convert.ToString(Session["strName"]);
            string EmpCode = Convert.ToString(Session["strEmployeeCode"]);
            var objProfile = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == EmpCode).FirstOrDefault();
            var objBeneficiary = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == EmpCode).ToList();

            int year = DateTime.Now.Year;
            DateTime DateAsOnDate = new DateTime(year, 1, 1);
            foreach (var item in objBeneficiary)
            {              
                if (item.strRelation =="Self" && objProfile.IsEmployeeExpired!=true)
                {                    
                    int Age = (CalculateBeneficiaryAge(item.dtDOB));
                    int fkAgeBandId = obj.tbl_mstAgeBand.Where(x => x.intLowerAge <= Age && x.intUpperAge >= Age).FirstOrDefault().pk_AgeBand;
                    int fkInsuranceSlabId = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == fkAgeBandId).FirstOrDefault().pk_intInsuranceId;
                    item.intAge = Age;
                    item.fk_intAgeBand = fkAgeBandId;
                    item.fk_InsuranceSlabId = fkInsuranceSlabId;
                    item.dtAsOnDate = DateAsOnDate;
                    item.dtUpdatedate = current;
                    obj.Entry(item).State = EntityState.Modified;
                    obj.SaveChanges();

                }
                if (item.strRelation == "Spouse" && objProfile.IsSpouseExpired!= true)
                {
                    int Age = (CalculateBeneficiaryAge(item.dtDOB));
                    int fkAgeBandId = obj.tbl_mstAgeBand.Where(x => x.intLowerAge <= Age && x.intUpperAge >= Age).FirstOrDefault().pk_AgeBand;
                    int fkInsuranceSlabId = obj.tbl_mstInsuranceSlab.Where(x => x.fk_AgeBandId == fkAgeBandId).FirstOrDefault().pk_intInsuranceId;
                    item.intAge = Age;
                    item.fk_intAgeBand = fkAgeBandId;
                    item.fk_InsuranceSlabId = fkInsuranceSlabId;
                    item.dtAsOnDate = DateAsOnDate;
                    item.dtUpdatedate = current;
                    obj.Entry(item).State = EntityState.Modified;
                    obj.SaveChanges();
                }
               
            }
            return RedirectToAction("Dashboard",new { msg="Age Updated Successfully"});
            
        }

        #region Health Card
        public ActionResult  ExEmployeeHeathCard()
        {
            if(Session["Pk_intID"] == null)
            {
                return RedirectToAction("Login");
            }
          int PkProfileId = Convert.ToInt32(Session["Pk_intID"]);
          string EmpName = Convert.ToString(Session["strName"]);
          string EmpCode = Convert.ToString(Session["strEmployeeCode"]);

            var objEmployee = obj.VW_ExEmployeeBeneficiary.Where(x => x.pk_intEmployeeId == PkProfileId).FirstOrDefault();
            var objBeneficiary = obj.tbl_mstExEmployee_Beneficiary.Where(x=>x.strEmployeeCode == EmpCode).ToList();

            var objEmployeeProfile = obj.VWExEmployeeProfileDetails_New.Where(x => x.strEmployeeCode == EmpCode).FirstOrDefault();
            var objEmpProfiletbl = obj.tbl_mstExEmployeeProfileDetails.Where(x => x.strEmployeeCode == EmpCode).FirstOrDefault();
            string OffiCeCode = objEmployeeProfile.strOfficeCode;
            string EmployeeCode = objEmployeeProfile.strEmployeeCode;
            string HealthCardNo = "";

            //string YearOfRetirement = Convert.ToString(objEmployeeProfile.intYearOfRetirement.Value);
            //HealthCardNo = OffiCeCode.Substring(0, 1) + YearOfRetirement.Substring(2) + EmployeeCode;

            string EmployeesCode = objEmployeeProfile.strEmployeeCode;
            DateTime RetirementDate = obj.tbl_mstExEmployee_Beneficiary.Where(x => x.strEmployeeCode == EmployeesCode).FirstOrDefault().dtRetirementDate.Value;
            //DateTime DateOfRetirement = Convert.ToDateTime(RetirementDate);
            string lastTwoDigitsOfYear = RetirementDate.ToString("yy");
            HealthCardNo = OffiCeCode.Substring(0, 1) + lastTwoDigitsOfYear + EmployeeCode;

            //Avishake
            //DateTime DateOfRetirement = Convert.ToDateTime(objEmployeeProfile.dtRetirementDate.Value);
            //string lastTwoDigitsOfYear = DateOfRetirement.ToString("yy");
            //HealthCardNo = OffiCeCode.Substring(0, 1) + lastTwoDigitsOfYear + EmployeeCode;
            //Avishake

            //string HealthCard = HealthCardNo(EmpCode);
            objEmpProfiletbl.strHealthCardNo = HealthCardNo;
            obj.Entry(objEmpProfiletbl).State = EntityState.Modified;
            obj.SaveChanges();
            ViewBag.strHealthCardNo = HealthCardNo;
            ViewBag.DOBEmp = objBeneficiary.Where(x => x.strRelation == "Self").FirstOrDefault().dtDOB.ToShortDateString();
            if (objEmployee.strSpouseName != null)
            {
                ViewBag.DOBSpouse = objBeneficiary.Where(x => x.strRelation == "Spouse").FirstOrDefault().dtDOB.ToShortDateString();
            }
            ViewBag.Validity = new DateTime(DateTime.Now.Year, 12, 31).ToShortDateString();
            return View(objEmployee);
            //return View();
        }

        #endregion

        #region Money Receipt
        public ActionResult ExEmployeeMoneyReceipt()
        {
            if (Session["Pk_intID"] == null)
            {
                ViewBag.CurrencySymbol = CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol;
                return RedirectToAction("Login");
            }
            return View(); 
        }
        #endregion

    }
}

