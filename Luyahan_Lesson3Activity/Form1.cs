using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Luyahan_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void btnClearStudent_Click(object sender, EventArgs e)
        {
            txtStudname.Clear();
            cmbProgram.Text = " ";
            txtStudnum.Clear();
            cmbYearLevel.Text = " ";
            cmbMode.Text = " ";
            cmbScholar.Text = " ";
			txtStudname.Focus();



        }

        private void textBox26_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
			int lecUnit1, lecUnit2, lecUnit3, lecUnit4, lecUnit5, lecUnit6, lecUnit7;
			int labUnit1, labUnit2, labUnit3, labUnit4, labUnit5, labUnit6, labUnit7;
			int credit1, credit2, credit3, credit4, credit5, credit6, credit7;
			int totalCredit;

			if(int.TryParse(txtLec1.Text, out lecUnit1) && int.TryParse(txtLab1.Text, out labUnit1) && int.TryParse(txtLec2.Text, out lecUnit2) && int.TryParse(txtLab2.Text, out labUnit2) 
				&& int.TryParse(txtLec3.Text, out lecUnit3) && int.TryParse(txtLab3.Text, out labUnit3) 
				&& int.TryParse(txtLec4.Text, out lecUnit4) && int.TryParse(txtLab4.Text, out labUnit4) 
				&& int.TryParse(txtLec5.Text, out lecUnit5) && int.TryParse(txtLab5.Text, out labUnit5) 
				&& int.TryParse(txtLec6.Text, out lecUnit6) && int.TryParse(txtLab6.Text, out labUnit6) 
				&& int.TryParse(txtLec7.Text, out lecUnit7) && int.TryParse(txtLab7.Text, out labUnit7))
			{
				credit1 = lecUnit1 + labUnit1;
				credit2 = lecUnit2 + labUnit2;
				credit3 = lecUnit3 + labUnit3;
				credit4 = lecUnit4 + labUnit4;
				credit5 = lecUnit5 + labUnit5;
				credit6 = lecUnit6 + labUnit6;
				credit7 = lecUnit7 + labUnit7;
				lblCred1.Text = credit1.ToString();
				lblCred2.Text = credit2.ToString();
				lblCred3.Text = credit3.ToString();
				lblCred4.Text = credit4.ToString();
				lblCred5.Text = credit5.ToString();
				lblCred6.Text = credit6.ToString();
				lblCred7.Text = credit7.ToString();
				totalCredit = credit1 + credit2 + credit3 + credit4 + credit5 + credit6 + credit7;
				txtTotalCredit.Text = totalCredit.ToString();

				int totalLecUnits = lecUnit1 + lecUnit2 + lecUnit3 + lecUnit4 + lecUnit5 + lecUnit6 + lecUnit7;
				int totalLabUnits = labUnit1 + labUnit2 + labUnit3 + labUnit4 + labUnit5 + labUnit6 + labUnit7;
				double lecfee = totalLecUnits * 1500;
				double comlabfee = totalLabUnits * 2500;
				double miscfee = comlabfee + 4500 + 450 + 2000;
				double grandtotal = lecfee + miscfee;
				double downpayment = 8000;
				

				txtTuitionFee.Text = lecfee.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
				txtMiscFee.Text = miscfee.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
				txtComlabFee.Text = comlabfee.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
				txtCiscoFee.Text = "₱4500.00";
				txtSAPFee.Text = "₱2000.00";
				txtBookletFee.Text = "₱450.00";
				txtTotalOtherFee.Text = miscfee.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
				txtDownpayment.Text = downpayment.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
				txtGrandTotal.Text = grandtotal.ToString("C", CultureInfo.GetCultureInfo("en-PH"));

				if(cmbScholar.SelectedItem != null)
				{
					string scholartype = cmbScholar.SelectedItem.ToString();
					if (scholartype == "25% Scholarship")
					{
						txtPayMode.Text = "Installment - 25% Scholarship ";
						double discount = grandtotal * 0.25;
						double amountdue = grandtotal - discount;
						double installment1 = (amountdue - downpayment) /3 ;
						txtDiscount.Text = discount.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txtInstallCharge.Text = (installment1 * 3).ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txtAmountDue.Text = amountdue.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txt1st.Text = installment1.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txt2nd.Text = installment1.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txt3rd.Text = installment1.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
					}
					else if (scholartype == "50% Scholarship")
					{
						txtPayMode.Text = "Installment - 50% Scholarship ";
						double discount = grandtotal * 0.5;
						double amountdue = grandtotal - discount;
						double installment2 = (amountdue - downpayment) / 3;
						txtDiscount.Text = discount.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txtInstallCharge.Text = (installment2*3).ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txtAmountDue.Text = amountdue.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txt1st.Text = installment2.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txt2nd.Text = installment2.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txt3rd.Text = installment2.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
					}
					else if (scholartype == "Full Scholarship")
					{
						txtPayMode.Text = "Full Scholarship";
						double discount = grandtotal;
						double amountdue = 0;
						txtDownpayment.Text = "₱0.00";
						txtDiscount.Text = discount.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txtInstallCharge.Text = "₱0.00";
						txtAmountDue.Text = amountdue.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txt1st.Text = "₱0.00";
						txt2nd.Text = "₱0.00";
						txt3rd.Text = "₱0.00";
					}
					else
					{
						txtPayMode.Text = "Installment";
						double installment = (grandtotal - downpayment) / 3;
						txtDiscount.Text = "₱0.00";
						txtAmountDue.Text = grandtotal.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txtInstallCharge.Text = (installment * 3).ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txt1st.Text = installment.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txt2nd.Text = installment.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
						txt3rd.Text = installment.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
					}

				}
				else
				{
					txtPayMode.Text = "Installment";
					double installment = (grandtotal - downpayment) / 3;
					txtDiscount.Text = "₱0.00";	
					txtAmountDue.Text = grandtotal.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
					txtInstallCharge.Text = (installment * 3).ToString("C", CultureInfo.GetCultureInfo("en-PH"));
					txt1st.Text = installment.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
					txt2nd.Text = installment.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
					txt3rd.Text = installment.ToString("C", CultureInfo.GetCultureInfo("en-PH"));
				}


			}
			else
			{
				MessageBox.Show("Please enter valid numeric values for lecture and laboratory units.");
			}

		}

        private void btnClearSched_Click(object sender, EventArgs e)
        {
            txtCourse1.Clear();
			txtCourse2.Clear();
			txtCourse3.Clear();
			txtCourse4.Clear();
			txtCourse5.Clear();
			txtCourse6.Clear();
			txtCourse7.Clear();

            txtSection1.Clear();
			txtSection2.Clear();
			txtSection3.Clear();
			txtSection4.Clear();
			txtSection5.Clear();
			txtSection6.Clear();
			txtSection7.Clear();

            txtDesc1.Clear();
			txtDesc2.Clear();
			txtDesc3.Clear();
			txtDesc4.Clear();
			txtDesc5.Clear();
			txtDesc6.Clear();
			txtDesc7.Clear();

            txtLec1.Clear();
			txtLec2.Clear();
			txtLec3.Clear();
			txtLec4.Clear();
			txtLec5.Clear();
			txtLec6.Clear();
			txtLec7.Clear();

            txtLab1.Clear();
			txtLab2.Clear();
			txtLab3.Clear();
			txtLab4.Clear();
			txtLab5.Clear();
			txtLab6.Clear();
			txtLab7.Clear();

            lblCred1.Text = " ";
			lblCred2.Text = " ";
			lblCred3.Text = " ";
			lblCred4.Text = " ";
			lblCred5.Text = " ";
			lblCred6.Text = " ";
			lblCred7.Text = " ";
            txtTotalCredit.Clear();

            txtTime1.Clear();
			txtTime2.Clear();
			txtTime3.Clear();
			txtTime4.Clear();
			txtTime5.Clear();
			txtTime6.Clear();
			txtTime7.Clear();

            txtDay1.Clear();
			txtDay2.Clear();
			txtDay3.Clear();
			txtDay4.Clear();
			txtDay5.Clear();
			txtDay6.Clear();
			txtDay7.Clear();

			txtRoom1.Clear();
			txtRoom2.Clear();
			txtRoom3.Clear();
			txtRoom4.Clear();
			txtRoom5.Clear();
			txtRoom6.Clear();
			txtRoom7.Clear();

			txtTuitionFee.Clear();
			txtMiscFee.Clear();
			txtComlabFee.Clear();
			txtSAPFee.Clear();
			txtCiscoFee.Clear();
			txtTotalOtherFee.Clear();
			txtInstallCharge.Clear();
			txtDownpayment.Clear();
			txt1st.Clear();
			txt2nd.Clear();
			txt3rd.Clear();
			txtBookletFee.Clear();
			txtPayMode.Clear();
			txtAmountDue.Clear();
			txtGrandTotal.Clear();
			txtDiscount.Clear();

		}

        private void cmbProgram_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbScholar_SelectedIndexChanged(object sender, EventArgs e)
        {

		}

        private void btnExit_Click(object sender, EventArgs e)
        {
			this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
