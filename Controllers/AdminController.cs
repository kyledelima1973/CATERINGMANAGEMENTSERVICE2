using FoodWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FoodWeb.Controllers
{
    public class AdminController : Controller
    {
        AppFoodDbContext db = new AppFoodDbContext();

        public object ViewBag { get; private set; }

        // GET: Admin
        public IActionResult Index()
        {
            var adminIdInCookie = Request.Cookies["AdminInfo_idAdmin"];
            var adminEmailInCookie = Request.Cookies["AdminInfo_Email"];
            if (adminIdInCookie != null && adminEmailInCookie != null)
            {
                return View();
            }
            else
            {
                var userInCookie = Request.Cookies["UserInfo"];
                if (userInCookie != null)
                {
                    return RedirectToAction("Index", "Products");
                }
                else
                {
                    return RedirectToAction("LoginAdmin", "Admin");
                }
            }
        }

        private IActionResult RedirectToAction(string v1, string v2)
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        public IActionResult LoginAdmin()
        {
            var adminIdInCookie = Request.Cookies["AdminInfo_idAdmin"];
            var adminEmailInCookie = Request.Cookies["AdminInfo_Email"];
            if (adminIdInCookie != null && adminEmailInCookie != null)
            {
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                var userInCookie = Request.Cookies["UserInfo"];
                if (userInCookie != null)
                {
                    return RedirectToAction("Index", "Products");
                }
                else
                {
                    return View();
                }
            }
        }

        private IActionResult View()
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LoginAdmin(AdminLogin model)
        {
            var data = db.adminLogin.Where(s => s.Email.Equals(model.Email) && s.Password.Equals(model.Password)).ToList();
            if (data.Count() > 0)
            {
                var cookieOptions = new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddMonths(1)
                };
                Response.Cookies.Append("AdminInfo_idAdmin", Convert.ToString(data.FirstOrDefault().adminid), cookieOptions);
                Response.Cookies.Append("AdminInfo_Email", Convert.ToString(data.FirstOrDefault().Email), cookieOptions);
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                ViewBag.Message = "Login failed";
                return RedirectToAction("LoginAdmin");
            }
        }

        public IActionResult LogoutAdmin()
        {
            Response.Cookies.Delete("AdminInfo_idAdmin");
            Response.Cookies.Delete("AdminInfo_Email");
            return RedirectToAction("LoginAdmin");
        }

        public IActionResult ListOfOrders()
        {
            var adminIdInCookie = Request.Cookies["AdminInfo_idAdmin"];
            var adminEmailInCookie = Request.Cookies["AdminInfo_Email"];
            if (adminIdInCookie != null && adminEmailInCookie != null)
            {
                float t = 0;
                List<Order> order = db.orders.ToList<Order>();
                foreach (var item in order)
                {
                    t += item.Order_Bill;
                }
                TempData["OrderTotal"] = t;
                return View(order);
            }
            else
            {
                var userInCookie = Request.Cookies["UserInfo"];
                if (userInCookie != null)
                {
                    return RedirectToAction("Index", "Products");
                }
                else
                {
                    return RedirectToAction("LoginAdmin", "Admin");
                }
            }
        }

        public IActionResult ListOfInvoices()
        {
            var adminIdInCookie = Request.Cookies["AdminInfo_idAdmin"];
            var adminEmailInCookie = Request.Cookies["AdminInfo_Email"];
            if (adminIdInCookie != null && adminEmailInCookie != null)
            {
                float t = 0;
                List<InvoiceModel> invoice = db.invoiceModel.ToList<InvoiceModel>();
                foreach (var item in invoice)
                {
                    t += item.Total_Bill;
                }
                TempData["InvoiceTotal"] = t;
                return View(invoice);
            }
            else
            {
                var userInCookie = Request.Cookies["UserInfo"];
                if (userInCookie != null)
                {
                    return RedirectToAction("Index", "Products");
                }
                else
                {
                    return RedirectToAction("LoginAdmin", "Admin");
                }
            }
        }
    }
}