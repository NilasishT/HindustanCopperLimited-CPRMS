                                   using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using HCLExEmployee.Models;

namespace HCLExEmployee.Controllers
{
    public class BaseController : Controller
    {
        //
        // GET: /Base/

        public List<MenuModel> BuildMenu(object userid)
        {
            List<MenuModel> lstMenu = new List<MenuModel>();

            if (userid == null)
                return lstMenu;

            using (var db = new HCLExEmployeeContext())
            {

                lstMenu = db.GetUserMenu(Convert.ToInt32(userid), Session["UserType"].ToString()).ToList();
                var searchMenuText = Request.QueryString["q"];

                if (searchMenuText != null)
                {
                    lstMenu = lstMenu.Where(t => t.strMenuText.ToLower().Contains(searchMenuText.ToLower())).ToList();
                }

                return lstMenu;
            }
        }

        [HttpPost]
        public ActionResult ModuleChange(int intModuleId, string strModuleName)
        {
            string redirectUrl = "";
            string actionName = "Index";
            string controllerName = "Home";
            var routeValues = Request.RequestContext.RouteData.Values;
            if (routeValues != null)
            {
                if (routeValues.ContainsKey("controller"))
                {
                    controllerName = Request.RequestContext.RouteData.Values["controller"].ToString();
                }
                if (routeValues.ContainsKey("action"))
                {
                    actionName = Request.RequestContext.RouteData.Values["action"].ToString();
                }
            }

            Session["ModuleId"] = intModuleId;
            Session["ModuleName"] = strModuleName;
            var userId = Session["UserId"];
            Session["Menu"] = new JavaScriptSerializer().Serialize(BuildMenu(Convert.ToInt32(userId)));
            if (controllerName.ToLower() == "usermenu" && actionName.ToLower() == "index")
            {
                redirectUrl = new UrlHelper(Request.RequestContext).Action(actionName, controllerName);
            }
            else
            {
                redirectUrl = new UrlHelper(Request.RequestContext).Action("Index", "Home");
            }
            return Json(new { Url = redirectUrl });
        }


        public List<MenuModel> GetMenuWithFullMenuPath(object userId)
        {
            if (userId == null)
            {
                return new List<MenuModel>();
            }
            var db = new HCLExEmployeeContext();
            var menus = db.GetUserRightList(Convert.ToInt32(userId)).ToDictionary(r => r.pk_intMenuId);
            Func<MenuModel, IEnumerable<MenuModel>> traverseUp = null;
            traverseUp = r =>
            {
                var rs = new[] { r, };
                if (r.intMenuParentId == 0)
                {
                    return rs;
                }
                else
                {
                    return traverseUp(menus[r.intMenuParentId]).Concat(rs);
                }
            };
            var menuList = db.GetUserRightList(Convert.ToInt32(userId));
            var menuModelList = new List<MenuModel>();
            foreach (var objMenu in menuList)
            {
                var model = new MenuModel();
                model.bitViewRight = objMenu.bitViewRight;
                model.bitCreateRight = objMenu.bitCreateRight;
                model.bitEditRight = objMenu.bitDeleteRight;
                model.bitEditRight = objMenu.bitEditRight;
                model.bitApprovalRight = objMenu.bitApprovalRight;
                model.intMenuParentId = objMenu.intMenuParentId;
                model.pk_intMenuId = objMenu.pk_intMenuId;
                model.strMenuFullpath = string.Join(" / ", traverseUp(objMenu).Select(r => r.strMenuText));
                menuModelList.Add(model);
            }
            return menuModelList;

        }
    }
}
