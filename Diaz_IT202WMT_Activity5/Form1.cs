using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diaz_IT202WMT_Activity5
{
    public partial class txtform1 : Form
    {
        public txtform1()
        {
            InitializeComponent();
        }

        private void btnGrossIncome_Click(object sender, EventArgs e)
        {
            {
                // BASIC INCOME
                double basicRate = Convert.ToDouble(txtBasicRate.Text);
                double basicHours = Convert.ToDouble(txtBasicHours.Text);
                double basicIncome = basicRate * basicHours;
                txtBasicIncome.Text = basicIncome.ToString("N2");

                // HONORARIUM INCOME
                double honorRate = Convert.ToDouble(txtHonorariumRate.Text);
                double honorHours = Convert.ToDouble(txtHonorariumHours.Text);
                double honorIncome = honorRate * honorHours;
                txtHonorariumIncome.Text = honorIncome.ToString("N2");

                // OTHER INCOME
                double otherRate = Convert.ToDouble(txtOtherRate.Text);
                double otherHours = Convert.ToDouble(txtOtherHours.Text);
                double otherIncome = otherRate * otherHours;
                txtOtherIncome.Text = otherIncome.ToString("N2");

                // GROSS INCOME
                double grossIncome = basicIncome + honorIncome + otherIncome;
                txtGrossIncome.Text = grossIncome.ToString("N2");

                // REGULAR DEDUCTIONS
                double sss = grossIncome * 0.045; // example 4.5%
                double philhealth = grossIncome * 0.0125; // example 1.25%
                double pagibig = 200.00; // fixed
                double tax = grossIncome * 0.10; // example 10%

                txtSSSContribution.Text = sss.ToString("N2");
                txtPhilHealthContribution.Text = philhealth.ToString("N2");
                txtPhilHealthContribution.Text = pagibig.ToString("N2");
                txtIncomeTaxContribution.Text = tax.ToString("N2");
            }
        }

        private void btnNetIncome_Click(object sender, EventArgs e)
        {
            {
                double grossIncome = Convert.ToDouble(txtGrossIncome.Text);

                // REGULAR DEDUCTIONS
                double sss = Convert.ToDouble(txtSSSContribution.Text);
                double philhealth = Convert.ToDouble(txtPhilHealthContribution.Text);
                double pagibig = Convert.ToDouble(txtPagibigContribution.Text);
                double tax = Convert.ToDouble(txtIncomeTaxContribution.Text);

                // OTHER DEDUCTIONS
                double sssLoan = Convert.ToDouble(txtSSSLoan.Text);
                double pagibigLoan = Convert.ToDouble(txtPagibigLoan.Text);
                double facultyDeposit = Convert.ToDouble(txtFacultySavingsDeposit.Text);
                double facultyLoan = Convert.ToDouble(txtFacultySavingsLoan.Text);
                double salaryLoan = Convert.ToDouble(txtSalaryLoan.Text);
                double otherLoans = Convert.ToDouble(txtOtherLoans.Text);

                // TOTAL DEDUCTIONS
                double totalDeductions = sss + philhealth + pagibig + tax +
                                         sssLoan + pagibigLoan + facultyDeposit +
                                         facultyLoan + salaryLoan + otherLoans;

                txtTotalDeductions.Text = totalDeductions.ToString("N2");

                // NET INCOME
                double netIncome = grossIncome - totalDeductions;
                txtNetIncome.Text = netIncome.ToString("N2");
            }
        }

        private void txtform1_Load(object sender, EventArgs e)
        {

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    c.Text = "";
                }
            }
        }

        private void s_Click(object sender, EventArgs e)
        {
            {
                frmPayslip report = new frmPayslip();

                // BASIC INFORMATION
                report.lblCompany.Text = "Lyceum of the Philippines University Cavite";
                report.lblEmployeeCode.Text = txtEmployeeNumber.Text;
                report.lblEmployeeName.Text = txtFirstName.Text + " " +
                                              txtMiddleName.Text + " " +
                                              txtSurname.Text;
                report.lblDepartment.Text = txtDepartment.Text;
                report.lblCutOff.Text = dtpPaydate.Text;
                report.lblPayPeriod.Text = dtpPaydate.Text;

                // EARNINGS
                report.lblBasicPay.Text = txtBasicIncome.Text;
                report.lblOvertime.Text = txtOtherIncome.Text;
                report.lblHonorarium.Text = txtHonorariumIncome.Text;
                report.lblHonorariumAdjustment.Text = "0";
                report.lblSubstitution.Text = "0";
                report.lblTardy.Text = "0";

                // DEDUCTIONS
                report.lblSSS.Text = txtSSSContribution.Text;
                report.lblPhilhealth.Text = txtPhilHealthContribution.Text;
                report.lblWithholdingTax.Text = txtIncomeTaxContribution.Text;
                report.lblHDMF.Text = txtPagibigContribution.Text;
                report.lblSSSWisp.Text = "750.00";

                // SUMMARY
                report.lblGrossEarnings.Text = txtGrossIncome.Text;
                report.lblTotalDeductions.Text = txtTotalDeductions.Text;
                report.lblNetPay.Text = txtNetIncome.Text;

                report.Show();
            }
        }
    }
}
