using System.Text.RegularExpressions;
namespace formularz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            luwaga.ForeColor = Color.Red;
            luwaga.Hide();
            busun.Hide();
        }

        private void bdodaj_MouseClick(object sender, MouseEventArgs e)
        {
            if (tnazwa.Text != "" && tnazwa.Text != null)
            {
                luwaga.Hide();
                if (temail.Text != "" && temail.Text != null)
                {
                    luwaga.Hide();
                    string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                    if (Regex.IsMatch(temail.Text, pattern))
                    {
                        luwaga.Hide();
                        if (thaslo.Text != "" && thaslo.Text != null)
                        {
                            luwaga.Hide();
                            if (thaslo.Text.Length > 8)
                            {
                                luwaga.Hide();
                                if (checkBox.Checked)
                                {
                                    lista.Items.Add(tnazwa.Text);
                                    tnazwa.Text = "";
                                    temail.Text = "";
                                    thaslo.Text = "";
                                    checkBox.Checked = false;
                                }
                                else
                                {
                                    luwaga.Show();
                                    luwaga.Text = "musisz zaakceptowac regulamin";
                                }
                            }
                            else
                            {
                                luwaga.Show();
                                luwaga.Text = "hasło musi mieć ponad 8 znaków";
                            }
                        }
                        else
                        {
                            luwaga.Show();
                            luwaga.Text = "hasło nie może być puste";
                        }
                    }
                    else
                    {
                        luwaga.Show();
                        luwaga.Text = "błąd adresu email";
                    }
                }
                else
                {
                    luwaga.Show();
                    luwaga.Text = "adres e-mail nie może być pusty";
                }
            }
            else
            {
                luwaga.Show();
                luwaga.Text = "błąd nazwy użytkownika";
            }
        }

        private void busun_MouseClick(object sender, MouseEventArgs e)
        {
            if (lista.SelectedItems.Count > 0)
            {
                lista.Items.Remove(lista.SelectedItems[0]);
            }
        }

        private void lista_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lista.SelectedItems.Count > 0)
            {
                busun.Show();
            }
            else
            {
                busun.Hide();
            }
        }
    }
}
