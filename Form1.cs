using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void UpdateSize()
        {
            UpdateTotalPrice();
            if (rbSmall.Checked)
            {
                lblSizeResult.Text= "Small";
            }

            if (rbMeduim.Checked)
            {
                lblSizeResult.Text = "Meduim";
            }


            if (rbLarge.Checked)
            {
                lblSizeResult.Text = "Large";
            }


        }

        void UpdateToppings()
        {
            UpdateTotalPrice();
            string sToppings = "";

            if(chkExtraGhees.Checked)
            {
                sToppings += "Extra Ghees ";
            }

            if (chkOnion.Checked)
            {
                sToppings += " ,Onion ";
            }

            if (chkOlives.Checked)
            {
                sToppings += " ,Olives ";
            }

            if (chkMushrooms.Checked)
            {
                sToppings += " ,Mushrooms ";
            }

            if (chkTomatoes.Checked)
            {
                sToppings += " ,Tomatoes ";
            }

            if (chkGreenPeppers.Checked)
            {
                sToppings += " ,Green Peppers ";
            }

            if (sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1, sToppings.Length - 1).Trim();
            }
            if (sToppings == "")
            {
               sToppings = "No Toppings";
            }
           
            lblTppingsResult.Text = sToppings;
        }

        void UpdateCrust()
        {
            UpdateTotalPrice();
            if (rbThin.Checked)
            {
                lblCrustTypeResult.Text = "Thin";
            }
            else
            {
                lblCrustTypeResult.Text = "Thick";
            }
        }
       
        void UpdateWhereToEat()
        {
            UpdateTotalPrice();
            if (rbEatIn.Checked)
            {
                lblWhereToEatResult.Text = "Eat In";
            }
            else
            {
                lblWhereToEatResult.Text = "Take Away";
            }
        }

        float GetSelectedSizePrice()
        {
            if(rbSmall.Checked)
            {
                return Convert.ToSingle(rbSmall.Tag);
            }
            else if(rbMeduim.Checked)
            {
                return Convert.ToSingle(rbMeduim.Tag);
            }
            else  
            {
                return Convert.ToSingle(rbLarge.Tag);
            }


            
        }
        float CalculateToppingsPrice()
        {
            float ToppingsTotalPrice = 0;
            if(chkExtraGhees.Checked)
            {
                ToppingsTotalPrice+=Convert.ToSingle(chkExtraGhees.Tag);
            }

            if (chkOnion.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkOnion.Tag);
            }


            if (chkOlives.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkOlives.Tag);
            }

            if (chkMushrooms.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkMushrooms.Tag);
            }

            if (chkGreenPeppers.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkGreenPeppers.Tag);
            }

            if (chkTomatoes.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkTomatoes.Tag);
            }

            return ToppingsTotalPrice;  

        }

        float GetSelectedCrutPrice()
        {
            if (rbThin.Checked)
            {
                return Convert.ToSingle(rbThin.Tag);
            }
            else
            {
                return Convert.ToSingle(rbThickCrust.Tag);
            }
        }

        float GetSelectedWherToEatPrice()
        {
            if (rbEatIn.Checked)
            {
                return Convert.ToSingle(rbEatIn.Tag);
            }
            else
            {
                return Convert.ToSingle(rbTakeOut.Tag);
            }
        }

       

        
        float CalculateTotalPrice()
        {
            return (GetSelectedSizePrice() + CalculateToppingsPrice() +
                   GetSelectedCrutPrice() + GetSelectedWherToEatPrice());

        }

        void UpdateTotalPrice()
        {
            
            lblTotalPriceResult.Text = " $ " + CalculateTotalPrice().ToString();
        }

        void UpdateOrderSummray()
        {
            UpdateSize();
            UpdateToppings();
            UpdateWhereToEat();
            UpdateCrust();
            UpdateTotalPrice();

        }


        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateOrderSummray();

        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void chkExtraGhees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }


        void ResetForm()
        {
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;
            gbCrustType.Enabled = true;
            btnOrderPizza.Enabled = true;


            //reset Toppings.
            chkExtraGhees.Checked = false;
            chkOnion.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkTomatoes.Checked = false;
            chkGreenPeppers.Checked = false;

            //reset CrustType
            rbThin.Checked = true;

            //reset Where to Eat
            rbEatIn.Checked = true;

            //Reset Order Button
            btnOrderPizza.Enabled = true;
        }
        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Confirm Order","Confirm",MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question)==DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success" 
                    ,MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                gbSize.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;
                gbCrustType.Enabled = false;
                btnOrderPizza.Enabled = false;

              
            }
            else
            {
                MessageBox.Show("Update Your Order", "Update"
                    , MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

       
    }
}