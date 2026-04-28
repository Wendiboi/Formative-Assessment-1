using System.ComponentModel;

namespace SectionAQuestion3
{
    public partial class Form1 : Form
    {
        BindingList<string> languages = new BindingList<string>();

        public Form1()
        {
            InitializeComponent();
            listBox.DataSource = languages;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            languages.Clear();
            languages.Add("C#");
        }

        private void addLanguage_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox.Text))
            {
                languages.Add(textBox.Text.Trim());
                textBox.Clear();
            }
        }

        private void removeLanguage_Click(object sender, EventArgs e)
        {
            if (listBox.SelectedItem != null)
            {
                languages.Remove((string)listBox.SelectedItem);
            }
            else
            {
                MessageBox.Show("Please select a language to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
