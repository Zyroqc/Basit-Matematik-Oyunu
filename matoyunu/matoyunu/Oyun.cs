using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace matoyunu
{
    public class Oyun
    {

        //toplama 2 
        //çıkarma 3
        //çarpma 6
        //bölme 4 puan olsun
        private List<int> ilksayi;
        private List<int> ikincisayi;
        private List<string> operatorler;
        public List<string> metin;
        public List<int> sonuclardizisi;
        public List<int> puanlar;
        public List<string> pasliMetin;
        public List<int> paslimetinsonuclar;
        public List<int> paslipuanlar;
        Random rnd = new Random();
        int toplama = 2;
        int cikarma = 3;
        int bolme = 4;
        int carpma = 6;
        public Oyun(int seviye) {
            ilksayi=new List<int>();
            ikincisayi=new List<int>();
            operatorler=new List<string>();
            sonuclardizisi = new List<int>();
            metin=new List<string>();
            puanlar=new List<int>();
            pasliMetin=new List<string>();
            paslimetinsonuclar=new List<int>();
            paslipuanlar=new List<int>();
            randomsoruuret(seviye);
            operatorUret();
            sonuclar(seviye);

        }


        private void randomsoruuret(int seviye)
        {
            
            for (int i = 0; i <20; i++) 
            {
                int deger1=rnd.Next(seviye);
                int deger2 = rnd.Next(seviye);
                if (deger1 > deger2 && deger2 != 0)
                {
                    ilksayi.Add(deger1);
                    ikincisayi.Add(deger2);
                }
                else {
                    i = i - 1;
                }
                
            }

            
        }
        private void operatorUret()
        {
            string[] dizi = { "+", "-", "*", "/" };
            for (int i = 0; i < 20; i++) 
            {
                int deger=rnd.Next(4);
                string islem=dizi[deger];
                operatorler.Add(islem);

            }

        }
        private void sonuclar(int seviye)
        {
            for (int i = 0; i < operatorler.Count; i++)
            {
                switch (operatorler[i])
                {
                    case "+":
                        sonuclardizisi.Add(ilksayi[i] + ikincisayi[i]);
                        metin.Add($"{ilksayi[i]} + {ikincisayi[i]} =");
                        puanlar.Add(toplama * seviye);
                        break;

                    case "-":
                        sonuclardizisi.Add(ilksayi[i] - ikincisayi[i]);
                        metin.Add($"{ilksayi[i]} - {ikincisayi[i]} =");
                        puanlar.Add(cikarma*seviye);
                        break;

                    case "*":
                        sonuclardizisi.Add(ilksayi[i] * ikincisayi[i]);
                        metin.Add($"{ilksayi[i]} x {ikincisayi[i]} =");
                        puanlar.Add(carpma*seviye);
                        break;

                    case "/":
                        if (ikincisayi[i] != 0 && ilksayi[i] % ikincisayi[i] == 0)
                        {
                            sonuclardizisi.Add(ilksayi[i] / ikincisayi[i]);
                            metin.Add($"{ilksayi[i]} / {ikincisayi[i]} =");
                            puanlar.Add(bolme*seviye);
                        }
                        else
                        {
                            ilksayi[i] = rnd.Next(1, seviye);
                            ikincisayi[i] = rnd.Next(1, seviye);
                            i--;
                            continue;
                        }
                        break;
                }
            }
        }
    }
}
