namespace WinFormsApp1
{
    public partial class Giris : Form
    {
        public Giris()
        {
            InitializeComponent();
            label4.Text = "";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void IDtext_TextChanged(object sender, EventArgs e)
        {

        }

        private void Parolatext_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string IDgirdi = IDtext.Text;
            string Parolagirdi = Parolatext.Text;
            AnaEkran anaform = new AnaEkran();
            if (IDgirdi == "Ali")
            {
                if (Parolagirdi == "0001")
                {
                    anaform.Show();
                    this.Hide();
                }
                else
                    label4.Text = "Yanlış parola.";
            }
            else if (IDgirdi == "Emirhan")
            {
                if (Parolagirdi == "0002")
                {
                    anaform.Show();
                    this.Hide();
                }
                else
                    label4.Text="Yanlış parola.";
            }
            else
                label4.Text="Böyle bir kullanıcı yok.";
        }   
    }
}
