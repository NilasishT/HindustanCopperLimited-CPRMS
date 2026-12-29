using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Web;
using System.Data;
using System.Web.Script.Serialization;
using System.Text;
using System.Drawing;
using Image = System.Web.UI.WebControls.Image;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Collections.Specialized;
using System.Net.Mail;
using System.Collections;
using System.ComponentModel;
using System.Security.Cryptography;
using HCLExEmployee.Models;
//File extention rename
using System.Runtime.InteropServices;
//File extention rename

namespace HCLExEmployee.GlobalClass
{
    public enum EnmDateFormat
    {
        DDMMYYYY,
        MMDDYYYY,
        YYYYMMDD
    }
    public class Utility
    {
        
        public static string SendSMS(string mobileNo, string messageText)
        {
            string retVal = "";
            try
            {
                string mVaayooUrl = "http://sms.shakambaree.com/unified.php?";
                string sndr = "DFSSMS";
                string usr = "info@dfssolutions.com";
                string pwd = "dataflow@1234";
                //string key = "7h71217dks41S417H7DK7121";

                if (mobileNo.Trim().Length > 0)
                {
                    mobileNo = mobileNo.Trim();

                    string strUrl = mVaayooUrl + "usr=" + usr + "&pwd=" + pwd + "&ph=" + mobileNo + "&sndr=" + sndr + "&text=" + messageText;
                    WebRequest request = HttpWebRequest.Create(strUrl);

                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                    Stream s = (Stream)response.GetResponseStream();
                    StreamReader readStream = new StreamReader(s);
                    retVal = readStream.ReadToEnd();
                    response.Close();
                    s.Close();
                    readStream.Close();

                }
            }
            catch (Exception ex)
            {
                retVal = ex.Message;
            }
            return retVal;
        }


        public static string SendEmail(string emailId, string subject, string message)
        {

            try
            {
                string cs = ConfigurationManager.ConnectionStrings["HCLExEmployeeEntities"].ConnectionString;
                if (cs != "Data Source=DFSSERVER;Initial Catalog=HCLCPRMSDb;User ID=sa;Password=dfs@123")
                {
                    //string appHost = "mail.dfssolutions.com";
                    //string appUserName = "donotreply@tiyafoundation.com";
                    string appUserName = "hcl_medical@hindustancopper.com";
                    //string appPwd = "info@2017#";
                    //string appPort = "25";
                    //string appSmtpClient = "mail.dfssolutions.com";

                    //var loginInfo = new NetworkCredential(appUserName, appPwd);

                    var msg = new MailMessage();


                    msg.From = new MailAddress(appUserName);
                    // msg.To.Add(new MailAddress(emailId));

                    string[] multi = emailId.Split(',');
                    foreach (string multiemailid in multi)
                    {
                        msg.To.Add(new MailAddress(multiemailid));
                    }
                    msg.Subject = subject;
                    msg.Body = @"<div id='container'>" +
                         "<div id='viewTable'  style='text-align: left;>" +

                                   "<h4 style='margin-bottom: 0; text-align: center; font-size: 20px; color:#4AD7D1'>" +
                                      "HCL CPRMS</h4>" +

                                //"<table align='center' style='border:#cccccc 2px solid; width: 500px; height: 200px; text-align: center;'>" +
                                "<table align='center'>" +
                                "<tr>" +
                                " <th colspan='3'></th>" +
                                "</tr>" +
                        //"<tr style='border-button:#cccccc 1px solid;'>" +
                                "<tr>" +
                                "<td colspan='3'>" + " " + message + " </td>" +
                                "</tr>" +
                                "<tr></tr>" +
                                "</table>" +
                                //"<h4></h4>" +
                                //"<h4></h4>" +
                                "</div>" +

                         "<div id='footer' style='clear: both; text-align: left; padding-top:20px;'> </div>";
                         //"<div id='footer' style='clear: both; text-align: left; color:#036'><a href='http://tiyafoundation.com/'><span  style='color:#036'>Tiya Foundation</span></a></div>" +
                        // "<div id='Div1' style='clear: both; text-align: center;'>" + "</div>";
                         //" <img src='http://tiyafoundation.com/Content/img/TFEmailLogo.png' style='height:80px; width:250px'>  ";

                    msg.IsBodyHtml = true;
                    msg.BodyEncoding = System.Text.Encoding.GetEncoding("utf-8");
                    msg.Priority = MailPriority.High;
                    //var client = new SmtpClient(appSmtpClient);
                    //SmtpClient client = new SmtpClient("smtp.gmail.com");
                    //smtpClient.Port = 587;
                    //client.Port = Convert.ToInt32(appPort);
                    //client.UseDefaultCredentials = false;
                    //client.Credentials = loginInfo;
                    //client.Send(msg);
                    SmtpClient SmtpClient = new SmtpClient();
                    //SmtpClient.Host = "127.0.0.1";
                    SmtpClient.Host = "hindustancopper.relay.tmes-in.trendmicro.com";
                    SmtpClient.Send(msg);
                }
            }
            catch
            {
                emailId = "";
            }

            return emailId;
        }

        public static List<string> GetAdminUserType()
        {
            return new List<string>() { "Admin", "User" };
        }

        public static List<string> GetUserType()
        {
            return new List<string>() { "User" };
        }

        public static TEntity EncryptModel<TEntity>(TEntity obj)
        {
            Type type = obj.GetType();
            PropertyInfo[] props = type.GetProperties();
            foreach (var prop in props)
            {
                if (prop.PropertyType.ToString() == "System.String")
                {
                    var getPropertyValue = prop.GetValue(obj, null);
                    if (getPropertyValue != null)
                    {
                        prop.SetValue(obj, Encrypt(getPropertyValue.ToString()), null);
                    }
                }
            }
            return obj;
        }

        public static TEntity DecryptModel<TEntity>(TEntity obj)
        {
            Type type = obj.GetType();
            PropertyInfo[] props = type.GetProperties();
            foreach (var prop in props)
            {
                if (prop.PropertyType.ToString() == "System.String")
                {
                    var getPropertyValue = prop.GetValue(obj, null);
                    if (getPropertyValue != null)
                    {
                        prop.SetValue(obj, Decrypt(getPropertyValue.ToString()), null);
                    }
                }
            }
            return obj;
        }


        public static string Encrypt(string clearText)
        {
            if (clearText != null)
            {
                string EncryptionKey = "MAKV2SPBNI99212";
                byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                            cs.Close();
                        }
                        clearText = Convert.ToBase64String(ms.ToArray());
                    }
                }
            }

            return clearText;
        }

        public static string Decrypt(string cipherText)
        {
            if (cipherText != null)
            {
                string EncryptionKey = "MAKV2SPBNI99212";
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
            }

            return cipherText;
        }



        public static string checkFileExtention(string ext)
        {
            string valid = "YES";
            ext = ext.ToLower();
            //if (ext == ".aspx" || ext == ".asp" || ext == ".php" || ext == ".jsp" || ext == ".html" || ext == ".exe" || ext == ".htm")
            //{
            //    valid="NO";
            //}
            return valid;
        }

        public static string SafeToLower(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            return value.ToLower();
        }

        public static string GenerateNumericOTP(int length)
        {
            string numbers = "0123456789";
            Random objrandom = new Random();
            string passwordString = "";
            string strrandom = string.Empty;
            for (int i = 0; i < length; i++)
            {
                int temp = objrandom.Next(0, numbers.Length);
                passwordString = numbers.ToCharArray()[temp].ToString();
                strrandom += passwordString;
            }
            return strrandom;
        }

        public static string GenerateAlphaNumericOTP(int length)
        {
            string numbers = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            Random objrandom = new Random();
            string passwordString = "";
            string strrandom = string.Empty;
            for (int i = 0; i < length; i++)
            {
                int temp = objrandom.Next(0, numbers.Length);
                passwordString = numbers.ToCharArray()[temp].ToString();
                strrandom += passwordString;
            }
            return strrandom;
        }
       
        //File extention rename
        [DllImport("urlmon.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = false)]
        static extern int FindMimeFromData(IntPtr pBC,
            [MarshalAs(UnmanagedType.LPWStr)] string pwzUrl,
            [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.I1, SizeParamIndex = 3)] byte[] pBuffer,
            int cbSize,
            [MarshalAs(UnmanagedType.LPWStr)] string pwzMimeProposed,
            int dwMimeFlags, out IntPtr ppwzMimeOut, int dwReserved);
        public static string getMimeFromFile(HttpPostedFileBase file)
        {
            string valid = "YES";
            IntPtr mimeout;

            int MaxContent = (int)file.ContentLength;
            if (MaxContent > 10240) MaxContent = 10240;

            byte[] buf = new byte[MaxContent];
            file.InputStream.Read(buf, 0, MaxContent);
            int result = FindMimeFromData(IntPtr.Zero, file.FileName, buf, MaxContent, null, 0, out mimeout, 0);

            if (result != 0)
            {
                Marshal.FreeCoTaskMem(mimeout);
                return "";
            }

            string mime = Marshal.PtrToStringUni(mimeout);
            Marshal.FreeCoTaskMem(mimeout);

            string mine = mime.ToLower();
            if (mine != "application/pdf" && mine != "image/x-png" && mine != "image/pjpeg")
            {
                valid = "NO";
            }

            return valid;
        }

    }
}