//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace LR5.FolderforModel
//{
//    public partial class UserControlName : UserControl
//    {
//        public UserControlName()
//        {
//            InitializeComponent();
//        }

//        private void UserControlName_Load(object sender, EventArgs e)
//        {

//        }
//    }
//}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using LR5.FolderforModel;

namespace LR5.FolderforModel
{
    public partial class UserControlName : UserControl
    {
        public UserControlName()
        {
            InitializeComponent();
        }

        public void Fill(Table_Motorbike Motorbike)
        {
            label2.Text = Motorbike.ID.ToString();
            label4.Text = Motorbike.Model;
            label6.Text = Motorbike.Brand;
            label8.Text = Motorbike.Price.ToString();
            label10.Text = Motorbike.Horsepower.ToString();
            label12.Text = Motorbike.Mileage.ToString();
            pictureBox1.Image = Image.FromFile($@"Pictures\{Motorbike.Picture}");

        }


    }
}
