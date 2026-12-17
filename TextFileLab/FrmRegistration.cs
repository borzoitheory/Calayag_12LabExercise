using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextFileLab
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string[] registrationData = new string[]
            {

                "Student No.: " + txtStudentNo.Text,
                "Full Name: " + txtLastName.Text + ", " + txtFirstName.Text + ", " + txtInitial.Text,
                "Program: " + cbProgram.Text,
                "Gender: " + cbGender.Text,
                "Age: " + txtAge.Text,
                "Birthday: " + dtpBirthday.Value.ToString("yyyy-MM-dd"),
                "Contact No.: " + txtContactNo.Text

            };

            string fileName = txtStudentNo.Text + ".txt";
            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, fileName)))
            {
                foreach (string line in registrationData)
                {
                    outputFile.WriteLine(line);
                }
            }

            MessageBox.Show($"Registration saved to {fileName} in My Documents.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
