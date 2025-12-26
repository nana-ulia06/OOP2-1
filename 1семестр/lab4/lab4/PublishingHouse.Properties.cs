using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public partial class PublishingHouse
    {
        public string NamePB { get; set; }
        public string Address { get; set; }
        public PublishingHouse(string namePB, string address)
        {
            NamePB = namePB;
            Address = address;
        }
    }
}
