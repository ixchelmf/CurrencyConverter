using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CurrencyConverter
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        double exchange = 20.0;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {
            
            
            if(double.TryParse(TextBox1.Text, out double pesos))
            {
                double txtboxMXN = Convert.ToDouble(TextBox1.Text);
                double conversion = txtboxMXN / exchange;
                TextBox2.TextChanged -= TextBox2_TextChanged;
                TextBox2.Text = conversion.ToString();
                TextBox2.TextChanged += TextBox2_TextChanged;
            }
            else 
            {
                TextBox2.Text = "Invalid. Not a number";   
            }
        }

        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(TextBox2.Text, out double usd))
            {
                double txtboxUSD = Convert.ToDouble(TextBox2.Text);
                double conversion = txtboxUSD * exchange;
                TextBox1.TextChanged -= TextBox1_TextChanged;
                TextBox1.Text = conversion.ToString();
                TextBox1.TextChanged += TextBox1_TextChanged;
            }
            else
            {
                TextBox1.Text = "Invalid. Not a number";
            }
        }
    }
}