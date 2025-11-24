using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace pert6_coba.Controllers
{
    public class HomeController : Controller
    {
        // GET: /Home/
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult ListCustomers()
        {
            List<pert6_coba.Models.Customer> customers = new
            List<pert6_coba.Models.Customer>();
            customers.Add(new pert6_coba.Models.Customer()
            {
                Id = 1,
                CompanyName = "Startup Pengingat Utang Online",
                ContactNo = "0812-7777-3030",
                ContactPerson = "Mas Deni",
                Description = "Aplikasi yang otomatis ngingetin temen lo yang pura-pura lupa utang. Notifikasi bisa diganti suara ibu-ibu.",
                Address = "Jl yang benar"
            });
            customers.Add(new pert6_coba.Models.Customer()
            {
                Id = 2,
                CompanyName = "PT Maju Mundur Cantik",
                ContactNo = "0812-3344-5566",
                ContactPerson = "Bu Santi yang Selalu Pusing",
                Description = "Perusahaan konsultan yang spesialis ngasih saran maju tapi abis itu nyuruh mundur lagi. Cocok buat klien bimbang.",
                Address = "Jl Mulu gak jadian"
            });

            customers.Add(new pert6_coba.Models.Customer()
            {
                Id = 3,
                CompanyName = "CV Sumber Kenyot Abadi",
                ContactNo = "0851-9988-2211",
                ContactPerson = "Bang Ucup",
                Description = "Jasa sedot WC panggilan 24 jam nonstop, bahkan saat lebaran mereka tetap standby. Motto: 'Tak sedot, tak sedot, tak bisa tidur.'",
                Address = "Jl jalan mas edi"
            });
            return View(customers);
        }

    }
}
