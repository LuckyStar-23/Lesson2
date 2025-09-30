using System.Text;

namespace Lesson2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            //groupBox1.Enabled = radioButton1.Checked;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            StringBuilder info = new StringBuilder();
            if (radioButton1.Checked)
                info.AppendLine("Gender: Female");
            else if (radioButton2.Checked)
                info.AppendLine("Gender: Male");
            else if (radioButton3.Checked)
                info.AppendLine("Gender: Prefer not to answer");

            string langString = "";
            if (checkBox1.Checked) langString += "Azerbaijani ";
            if (checkBox2.Checked) langString += "English ";
            if (checkBox2.Checked) langString += "Russian ";
            if (checkBox2.Checked) langString += "Others ";
            if (!string.IsNullOrEmpty(langString.Trim()))
            {
                info.AppendLine("Languages: " + langString);
            }

            string skillString = "";
            if (checkBox5.Checked) skillString += "C++ ";
            if (checkBox6.Checked) skillString += "C# ";
            if (checkBox7.Checked) skillString += "Java ";
            if (!string.IsNullOrEmpty(skillString.Trim()))
            {
                info.AppendLine("Programming skills: " + skillString);
            }


            if (listBox1.SelectedItem != null)
                info.AppendLine("City: " + listBox1.SelectedItem.ToString());


            if (comboBox1.SelectedItem != null)
                info.AppendLine("University: " + comboBox1.SelectedItem.ToString());

            MessageBox.Show(info.ToString(), "Collected Information");
        }
    }
}

