using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;

namespace pert6_coba.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [DisplayName("Nama Perusahaan")]
        public string CompanyName { get; set; }

        [DisplayName("Orang yang bisa dihubungi")]
        public string ContactPerson { get; set; }

        [DisplayName("Kontak Perusahaan")]
        public string ContactNo { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
    }
}