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
using System.Data.Entity;
using TiyaFoundation.Models;


namespace TiyaFoundation.GlobalClass
{
    public class Utility
    {


        public static string SendEmail(string emailId, string subject, string message)
        {

            try
            {
                string cs = ConfigurationManager.ConnectionStrings["TFEntities"].ConnectionString;
                if (cs != "Data Source=DFSSERVER;Initial Catalog=dbTiyaFoundation;User ID=sa;Password=dfs@123")
                {
                    //string appHost = "mail.dfssolutions.com";
                    string appUserName = "donotreply@tiyafoundation.com";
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
                         "<div id='viewTable'  style='text-align: left; border:#036 4px solid;' >" +

                                   "<h4 style='margin-bottom: 0; text-align: center; font-size: 20px; color:#036'>" +
                                      "Tiya Foundation (TF)</h4>" +

                                "<table align='center' style='border:#cccccc 2px solid; width: 500px; height: 200px; text-align: center;'>" +
                                "<tr>" +
                                " <th colspan='3'><img src='http://tiyafoundation.com/Content/img/logo.png' style='height:80px; width:250px'> </th>" +
                                "</tr>" +
                                "<tr style='border-button:#cccccc 1px solid;'>" +
                                "<td colspan='3'>" + " " + message + " </td>" +
                                "</tr>" +
                                "<tr></tr>" +
                                "</table>" +
                                "<h4></h4>" +
                                "<h4></h4>" +
                                "</div>" +

                         "<div id='footer' style='clear: both; text-align: left; padding-top:20px;'>" + " Thank you,</div>" +
                         "<div id='footer' style='clear: both; text-align: left; color:#036'><a href='http://tiyafoundation.com/'><span  style='color:#036'>Tiya Foundation</span></a></div>" +
                         "<div id='Div1' style='clear: both; text-align: center;'>" + "</div>" +
                         " <img src='http://tiyafoundation.com/Content/img/logo.png' style='height:80px; width:250px'>  ";

                    msg.IsBodyHtml = true;
                    msg.BodyEncoding = System.Text.Encoding.GetEncoding("utf-8");
                    msg.Priority = MailPriority.High;
                    //var client = new SmtpClient(appSmtpClient);
                    //SmtpClient client = new SmtpClient("smtp.gmail.com");
                    //smtpClient.Port = 587;
                    //client.EnableSsl = true;
                    //client.Port = Convert.ToInt32(appPort);
                    //client.UseDefaultCredentials = false;
                    //client.Credentials = loginInfo;
                    //client.Send(msg);
                    SmtpClient SmtpClient = new SmtpClient();
                    SmtpClient.Host = "127.0.0.1";
                    SmtpClient.Send(msg);
                }
            }
            catch
            {
                emailId = "";
            }

            return emailId;
        }


        public static string SendEmailWithHTMLBody(string emailId, string subject, string message)
        {

            try
            {
                string cs = ConfigurationManager.ConnectionStrings["TFEntities"].ConnectionString;
                if (cs != "Data Source=DFSSERVER;Initial Catalog=dbTiyaFoundation;User ID=sa;Password=dfs@123")
                {

                    string appUserName = "donotreply@tiyaFoundation.com";
                    //string appPwd = "Yoed$439";
                    //string appPort = "587";
                    //string appSmtpClient = "webmail.tripurauniv.ac.in";

                    //var loginInfo = new NetworkCredential(appUserName, appPwd);

                    var msg = new MailMessage();


                    msg.From = new MailAddress(appUserName);
                    //msg.To.Add(new MailAddress(emailId));
                    string[] multi = emailId.Split(',');
                    foreach (string multiemailid in multi)
                    {
                        msg.To.Add(new MailAddress(multiemailid));
                    }
                    msg.Subject = subject;
                    msg.Body = message;
                    msg.IsBodyHtml = true;
                    msg.BodyEncoding = System.Text.Encoding.GetEncoding("utf-8");
                    msg.Priority = MailPriority.High;
                    //var client = new SmtpClient(appSmtpClient);
                    //client.Port = Convert.ToInt32(appPort);
                    //client.UseDefaultCredentials = false;
                    //client.Credentials = loginInfo;
                    //client.Send(msg);
                    SmtpClient SmtpClient = new SmtpClient();
                    SmtpClient.Host = "127.0.0.1";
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

    }
}