using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonProjeÇalışması
{
    class student:person
    {   
        public student()
        {
            Console.WriteLine("bilgisiz bir student nesnesi oluşturuldu");
        }

        public student(string ad, int yas,int ogrenci_no) : base(ad, yas)
        {
            this.ogrenci_no = ogrenci_no;
            Console.WriteLine($"{ad} kişisi student nesnesi olarak {ogrenci_no} no'su ile oluşturuldu");
        }

        private int ogrenci_no;

        public int getOgrenciNo()
        {
            return ogrenci_no;
        }
        public void setOgrenciNo(int value)
        {
            ogrenci_no = value;
        }
    }
}
