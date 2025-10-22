using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonProjeÇalışması
{
    class person
    {
        private string ad;
        private int yas;

        public person(string ad, int yas)
        {
            this.ad = ad;
            this.yas = yas;
            Console.WriteLine($"{ad} kişisi başarıyla person nesnesi olarak oluşturuldu");
        }
        public person()
        {
            Console.WriteLine("bilgisiz bir person nesnesi oluşturuldu");
        }

        public int getYas()
        {
            return yas;
        }
        public void setYas(int value)
        {
            yas = value;
        }

        public string getAd()
        {
            return ad;
        }
        public void setAd(string value)
        {
            ad = value;
        }
    }
}
