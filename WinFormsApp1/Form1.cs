using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WinFormsApp1
{
    public class Cat
    {
        public string Name { get; set; } = "Unnamed";
        public DateTime Geburtsdatum { get; set; }

        public void SetName(string name)
        {
            this.Name = name;
        }
    }
    public partial class Form1 : Form
    {
        private Cat _cat = new();
        public Form1()
        {
            InitializeComponent();
            this.propertyGrid1.SelectedObject = this._cat;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
