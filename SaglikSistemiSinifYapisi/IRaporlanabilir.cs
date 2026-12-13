using System;
using System.Collections.Generic;
using System.Text;

namespace SaglikSistemiSinifYapisi
{
    public interface IRaporlanabilir
    {
        //Bunlar üyelerin etkileşim yaptığı Kilo kaydı,odak oturumu gibi oturumların içereceği ortak metodlar
        DateTime IslemTarihi { get;  }
        string OzetBilgiGetir();
    }
}
