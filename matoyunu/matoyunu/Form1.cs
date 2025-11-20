using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.IO;




namespace matoyunu
{
    public partial class Form1 : Form
    {
        public Button yeni = new Button();
        private int sorusayacForMetin;
        private int sorusayacForSonuc;
        private int seviye;
        private int dogrusayac;

        private int puan = 0;
        private int kalansure;
        Button btn = new Button();
        Oyun oyn;
        System.Windows.Forms.Label[] label = new System.Windows.Forms.Label[5];
        TextBox[] txt = new TextBox[5];
        Button[] pasbtn = new Button[5];
        public Form1()
        {
            InitializeComponent();
            

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] args = Environment.GetCommandLineArgs();
            seviye = 10;
            bool hileAktif = false;

            if (args.Length >= 3 && args[1].ToLower() == "open")
            {
                string seviyeArg = args[2].ToLower();

                if (seviyeArg == "all")
                {

                    seviye = 100000;
                    kalansure = 100000;
                    MessageBox.Show("Tüm seviyelerin kilidi açıldı! (Hile modu)");
                    hileAktif = true;
                }
                else if (int.TryParse(seviyeArg, out int hedefSeviye))
                {

                    seviye = (int)Math.Pow(10, hedefSeviye);
                    kalansure = 100000;
                    MessageBox.Show($"{hedefSeviye}. seviyeden başlandı! (Hile modu)");
                    hileAktif = true;
                }
            }
            if (!hileAktif)
            {
                OyunVerisiniYukle();
            }

            timer1.Interval = 1000;
            timer1.Start();
            label2.Text = $"Puan: {puan}";
            surelbl.Text = $"Süre: {kalansure}";
            oyn = new Oyun(seviye);
            lblolustur();
            SorulariGuncelle();
        }

        private void lblolustur( )
        {
            int satir = 0;
            for (int i = 0; i < 5; i++)
            {
                label[i] = new System.Windows.Forms.Label();
                label[i].AutoSize = true;
                label[i].Font = new Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
                label[i].Location = new Point(50,65+satir);
                label[i].Name = $"label{i + 1}";
                label[i].Size = new Size(86, 31);
                label[i].TabIndex = 0;
                label[i].Text = "";
                
                this.Controls.Add(label[i]);

                txt[i] = new TextBox();
                txt[i].Location = new Point(200, 70+satir);
                txt[i].Name = $"textBox{i+1}";
                txt[i].Size = new Size(64, 22);
                txt[i].TabIndex = 1;
                this.Controls.Add(txt[i]);

                pasbtn[i] = new Button();
                pasbtn[i].Location = new System.Drawing.Point(300, 65+satir);
                pasbtn[i].Name = $"button{i+1}";
                pasbtn[i].Size = new System.Drawing.Size(53, 32);
                pasbtn[i].TabIndex = 6;
                pasbtn[i].Text = "PAS";
                pasbtn[i].UseVisualStyleBackColor = true;
                pasbtn[i].Tag = i;
                pasbtn[i].Click += Pas_Click;
                
                this.Controls.Add(pasbtn[i]);

                satir = satir + 30;
            }


        }
        
        private void Pas_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int index = (int)btn.Tag;


            if (sorusayacForSonuc< 20)
            {
                oyn.pasliMetin.Add(oyn.metin[sorusayacForMetin - 5 + index]);
                oyn.paslimetinsonuclar.Add(oyn.sonuclardizisi[sorusayacForMetin - 5 + index]);
                oyn.paslipuanlar.Add(oyn.puanlar[sorusayacForMetin - 5 + index]);

            }


            txt[index].Text = "PAS";
            txt[index].Enabled = false;
            btn.Enabled = false;

        }

        private void SorulariGuncelle()
        {
            for (int i = 0; i < 5; i++)
            {
                if (!txt[i].Enabled)
                {
                    txt[i].Enabled = true;
                    pasbtn[i].Enabled = true;
                }

                label[i].Text = oyn.metin[sorusayacForMetin];
                txt[i].Text = "";
                sorusayacForMetin++;
                
                

            }
        }

        private void btn_click(object sender, EventArgs e)
        {
            seviye *= 10;
            if (seviye == 100000) 
            {
                MessageBox.Show($"Oyunumuz btimiştir,Puanınız:{puan}");
                OyunVerisiniKaydet();
                SkorKaydet();
                this.Close();
            }

            Button btn = sender as Button;
            if (dogrusayac < 11)
            {
                MessageBox.Show($"sonraki seviyeye geçemezsiniz Puanınız:{puan}");
                label1.Text += "";
                OyunVerisiniKaydet();
                SkorKaydet();
                this.Close();
            }


            if (dogrusayac >= 11 && dogrusayac <= 15)
            {
                label1.Text += "★";
            }
            else if (dogrusayac >= 16 && dogrusayac <= 18)
            {
                label1.Text += "★★";
            }
            else if (dogrusayac >= 19 && dogrusayac <= 20)
            {
                label1.Text += "★★★";
            }


            kalansure += 150;

            timer1.Stop();
            timer1.Start();


            sorusayacForMetin = 0;
            sorusayacForSonuc = 0;
            dogrusayac = 0;

            for (int i = 0; i < 5; i++)
            {
                label[i].Visible = true;
                txt[i].Visible = true;
                pasbtn[i].Visible = true;
                txt[i].Enabled = true;
                pasbtn[i].Enabled = true;
                txt[i].Text = "";
            }

            yeni.Visible = false;
            yeni.Enabled=false;
            button6.Visible = true;
            button6.Enabled = true;
            btn.Enabled = false;
            btn.Visible = false;


            oyn = new Oyun(seviye);
            SorulariGuncelle();
            
                
            
        }

        private void button6_Click(object sender, EventArgs e)
        {

            bool eksikVar = false;
            for (int i = 0; i < 5; i++)
            {
                if (string.IsNullOrEmpty(txt[i].Text))
                {
                    eksikVar = true;
                }
            }
            if (eksikVar)
            {
                MessageBox.Show("Boş kutucuk bırakma, bilmiyorsan PAS’a tıkla!");
                return;
            }
            int sayi;
            for (int i = 0; i < 5; i++)
            {
                if (txt[i].Text == "PAS")
                {
                    sorusayacForSonuc++;
                    continue;
                }
                if (!int.TryParse(txt[i].Text, out sayi))
                {
                    MessageBox.Show($"Lütfen {i + 1}. kutucuğa geçerli bir sayı gir!");
                    return;
                }

                sayi = Convert.ToInt32(txt[i].Text);
                if (sayi == oyn.sonuclardizisi[sorusayacForSonuc])
                {
                    dogrusayac++;
                    puan += oyn.puanlar[sorusayacForSonuc];

                }
                sorusayacForSonuc++;

            }
            label2.Text = $"Puan:{puan}";

            if (sorusayacForSonuc < 20)
            {
                SorulariGuncelle();
            }
            else
            {
                int sayac = oyn.pasliMetin.Count;

                if (sayac > 0)
                {
                    button6.Enabled = false;
                    button6.Visible = false;

                    yeni.Location = new Point(47, 250);
                    yeni.Name = "yenibtn";
                    yeni.Size = new Size(131, 44);
                    yeni.TabIndex = 11;
                    yeni.Text = "DEVAM ET";
                    yeni.UseVisualStyleBackColor = true;
                    yeni.Click += new EventHandler(this.Yeni_Click);
                    this.Controls.Add(yeni);

                    yeni.Enabled = true;
                    yeni.Visible = true;

                    int gosterilecekSayi = Math.Min(5, sayac);
                    for (int i = 0; i < gosterilecekSayi; i++)
                    {
                        label[i].Text = oyn.pasliMetin[i];
                        txt[i].Text = "";
                        txt[i].Enabled = true;
                        pasbtn[i].Enabled = true; 
                        txt[i].Visible = true;
                        label[i].Visible = true;
                        pasbtn[i].Visible = true;
                    }

                    for (int j = sayac; j < 5; j++)
                    {
                        label[j].Text = "";
                        txt[j].Visible = false;
                        pasbtn[j].Visible = false;
                    }


                }
                else
                {
                    button6.Enabled=false;
                    button6.Visible=false;


                    if (!this.Controls.Contains(btn))
                    {
                        btn.Location = new System.Drawing.Point(50, 314);
                        btn.Name = "seviyebutonu";
                        btn.Size = new System.Drawing.Size(351, 44);
                        btn.TabIndex = 13;
                        btn.Text = "Sonraki Seviye";
                        btn.UseVisualStyleBackColor = true;
                        btn.Click += new EventHandler(this.btn_click);


                        this.Controls.Add(btn);
                    }
                    btn.Enabled = true;
                    btn.Visible = true;
                    timer1.Stop();
                }
            }
        }

        private void Yeni_Click(object sender, EventArgs e)
        {
            bool eksikVar = false;
            int mevcutPasSayisi = Math.Min(5, oyn.pasliMetin.Count);


            for (int i = 0; i < mevcutPasSayisi; i++)
            {
                if (string.IsNullOrEmpty(txt[i].Text))
                {
                    eksikVar = true;
                }
            }
            if (eksikVar)
            {
                MessageBox.Show("Boş kutucuk bırakma, bilmiyorsan PAS’a tıkla!");
                return;
            }
            int sayi;
            List<int> silinecekIndeksler = new List<int>();
            for (int i = 0; i < mevcutPasSayisi; i++)
            {
                if (txt[i].Text == "PAS")
                {
                    silinecekIndeksler.Add(i);
                    txt[i].Enabled = false;       
                    txt[i].Text = "YANLIŞ";
                    continue;
                }
                if (!int.TryParse(txt[i].Text, out sayi))
                {
                    MessageBox.Show($"Lütfen {i + 1}. kutucuğa geçerli bir sayı gir!");
                    return;
                }

                sayi = Convert.ToInt32(txt[i].Text);
                if (sayi == oyn.paslimetinsonuclar[i])
                {
                    dogrusayac++;
                    puan += oyn.paslipuanlar[i];
                }

                silinecekIndeksler.Add(i);

            }
            label2.Text = $"Puan:{puan}";
            silinecekIndeksler.Reverse();
            foreach (int i in silinecekIndeksler)
            {
                oyn.pasliMetin.RemoveAt(i);
                oyn.paslimetinsonuclar.RemoveAt(i);
                oyn.paslipuanlar.RemoveAt(i);
            }

            if (oyn.pasliMetin.Count > 0)
            {
                int gosterilecekSayi = Math.Min(5, oyn.pasliMetin.Count);

                for (int i = 0; i < gosterilecekSayi; i++)
                {
                    label[i].Visible = true;
                    txt[i].Enabled = true;
                    txt[i].Visible = true;
                    pasbtn[i].Visible = true;
                    pasbtn[i].Enabled = true;

                    label[i].Text = oyn.pasliMetin[i];
                    txt[i].Text = "";
                }
                for (int i = gosterilecekSayi; i < 5; i++)
                {
                    label[i].Visible = false;
                    txt[i].Visible = false;
                    pasbtn[i].Visible = false;
                }



            }
            else 
            {
                yeni.Enabled = false;
                yeni.Visible  = false;
                if (!this.Controls.Contains(btn))
                {
                    btn.Location = new System.Drawing.Point(50, 314);
                    btn.Name = "seviyebutonu";
                    btn.Size = new System.Drawing.Size(351, 44);
                    btn.TabIndex = 13;
                    btn.Text = "Sonraki Seviye";
                    btn.UseVisualStyleBackColor = true;
                    btn.Click += new EventHandler(this.btn_click);

                    this.Controls.Add(btn);
                }
                btn.Enabled = true;
                btn.Visible = true;
            }

        }
        private void SkorKaydet()
        {
            string dosyaAdi = "skorlar.txt";
            string satir = $"{DateTime.Now:dd/MM/yyyy HH:mm} - Seviye: {seviye} - Puan: {puan}";
            File.AppendAllText(dosyaAdi, satir + Environment.NewLine);


        }

        private void OyunVerisiniKaydet()
        {
                string dosyaAdi = "oyunverisi.txt";
                List<string> satirlar = new List<string>();

                satirlar.Add(seviye.ToString());
                satirlar.Add(puan.ToString());
                satirlar.Add(kalansure.ToString()); 

                File.WriteAllLines(dosyaAdi, satirlar);
            
        }
        public void OyunVerisiniYukle()
        {
            string dosyaAdi = "oyunverisi.txt";

            if (File.Exists(dosyaAdi))
            {
                string[] satirlar = File.ReadAllLines(dosyaAdi);

                if (satirlar.Length >= 3)
                {
                    seviye = int.Parse(satirlar[0]);
                    puan = int.Parse(satirlar[1]);
                    kalansure = int.Parse(satirlar[2]);
                }

                MessageBox.Show($"Kaldığın yerden devam ediliyor!\nSeviye: {seviye}\nPuan: {puan}\nKalan Süre: {kalansure}");
            }
            else
            {
                seviye = 10;
                puan = 0;
                kalansure = 50;
            }

        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            OyunVerisiniKaydet();
            SkorKaydet();
        }


        private void timer1_Tick_1(object sender, EventArgs e)
        {
            kalansure--;

            surelbl.Text = $"Süre: {kalansure}";

            if (kalansure <= 0)
            {
                timer1.Stop();

                MessageBox.Show("Süre bitti!");
                OyunVerisiniKaydet();
                SkorKaydet();
                this.Close();
            }
        }
    }
}
