using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace moneycoin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void showbutton_Click(object sender, EventArgs e)
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            date.Text = today;
            string Day = "https://www.tcmb.gov.tr/kurlar/kurlar_tr.html";
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(Day);
            DateTime time = Convert.ToDateTime(xmlDoc.SelectSingleNode("//History_Date").Attributes["History"].Value);
            string usd = xmlDoc.SelectSingleNode("//Currency[@Code='USD']/ForexBuying").InnerXml;
            abddolar.Text = string.Format("{0:0.00}", Convert.ToDecimal(usd));
            string eur = xmlDoc.SelectSingleNode("//Currency[@Code='EUR']/ForexBuying").InnerXml;
           euromoney.Text = string.Format("{0:0.00}", Convert.ToDecimal(eur));
            string tL = xmlDoc.SelectSingleNode("//Currency[@Code='YTL']/ForexBuying").InnerXml;
            turkishmoney.Text = string.Format("{0:0.00}", Convert.ToDecimal(tL));



        }
    }
}
