using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonProjeÇalışması
{
    class teacher:person
    {   
        private string ders;

        public teacher(string ad,int yas,string ders) : base(ad,yas)
        {
            this.ders = ders;
            Console.WriteLine($"{ad} kişisi teacher sınıfında {ders} ile oluşturuldu");
        }
        public string getDers()
        {
            return ders;
        }
        public void setDers(string value)
        {
            ders = value;
        }
    }
}
