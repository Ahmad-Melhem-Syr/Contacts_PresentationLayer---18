using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;
namespace Contacts_PresentationLayer
{
    public partial class Frm_Contact_Maneger : Form
    {
        Panel     TopPanel;
        DataTable AllContacts;
        public Frm_Contact_Maneger()
        {
            InitializeComponent();
        }
        void Setup_Half_ColoredForm()
        {
            this.BackColor     = Color.White;

            TopPanel           = new Panel();
            TopPanel.BackColor = Color.FromArgb(28, 28, 40);

            TopPanel.Dock      = DockStyle.Top;
            TopPanel.Height    = this.ClientSize.Height / 2;

            this.Controls.Add(TopPanel);
            TopPanel.SendToBack();

            // ربط حدث الريسايز بشكل صحيح
            this.Resize += Form1_Resize;
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            if (TopPanel != null) TopPanel.Height = this.ClientSize.Height / 2;
        }
        void AutoSize_Form_To_DataGridView()
        {
            //==============================================================
            // ضبط حجم الفورم تلقائياً ليناسب البيانات
            // Auto Size Form to Fit DataGridView Data
            //==============================================================

            int ExtraBottomPadding = 40; // مساحة بسيطة تحت الجدول

            int FormBorderHeight = this.Height - this.ClientSize.Height;
            int FormBorderWidth  = this.Width  - this.ClientSize.Width;

            int DGVTop  = DGVContacts.Top;
            int DGVLeft = DGVContacts.Left;

            int NewClientHeight = DGVTop + DGVContacts.Height + ExtraBottomPadding;
            int NewClientWidth  =          DGVContacts.Width  + (DGVLeft * 2);

            this.Width  = NewClientWidth  + FormBorderWidth;
            this.Height = NewClientHeight + FormBorderHeight;

            // توسيط الفورم على الشاشة
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        void DataGridView_General_Behavior()
        {
            DGVContacts.SuspendLayout();

            //==============================================================
            // السلوك العام للجدول
            // DataGridView General Behavior
            //==============================================================

            DGVContacts.ReadOnly                 = true;
            DGVContacts.AllowUserToAddRows       = false;
            DGVContacts.AllowUserToDeleteRows    = false;
            DGVContacts.AllowUserToResizeRows    = false;
            DGVContacts.AllowUserToResizeColumns = true;

            DGVContacts.MultiSelect              = false;
            DGVContacts.SelectionMode            = DataGridViewSelectionMode.FullRowSelect;
        }
        void ScrollBars_Settings()
        {
            //==============================================================
            // إعدادات أشرطة التمرير
            // ScrollBars Settings
            //==============================================================

             DGVContacts.ScrollBars = ScrollBars.None;
           // DGVContacts.ScrollBars = ScrollBars.Vertical;
        }
        void Borders_Grid_Lines_Settings()
        {
            //==============================================================
            // إعدادات الحدود والخطوط
            // Borders & Grid Lines Settings
            //==============================================================

            DGVContacts.BorderStyle              = BorderStyle.None;
            DGVContacts.CellBorderStyle          = DataGridViewCellBorderStyle.SingleHorizontal;
            DGVContacts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            DGVContacts.GridColor                = Color.FromArgb(230, 232, 235);
        }
        void General_Background_Settings()
        {
            //==============================================================
            // إعدادات الخلفية العامة
            // General Background Settings
            //==============================================================

            DGVContacts.BackgroundColor = Color.White;
        }
        void Layout_Sizing_Settings()
        {
            //==============================================================
            // إعدادات التخطيط والحجم
            // Layout & Sizing Settings
            //==============================================================

            DGVContacts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            DGVContacts.Margin = new Padding(0, 6, 0, 6);

            DGVContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            DGVContacts.AutoSizeRowsMode    = DataGridViewAutoSizeRowsMode.None;
        }
        void Header_General_Settings()
        {
            //==============================================================
            // إعدادات رأس الجدول
            // Header General Settings
            //==============================================================

            DGVContacts.EnableHeadersVisualStyles   = false;
            DGVContacts.RowHeadersVisible           = false;
            DGVContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            DGVContacts.ColumnHeadersHeight         = 52;
        }
        void Header_Cell_Style_Settings()
        {
            //==============================================================
            // تنسيق رأس الجدول
            // Header Cell Style Settings
            //==============================================================

            DGVContacts.ColumnHeadersDefaultCellStyle.BackColor          = Color.FromArgb(28, 32, 40);

            DGVContacts.ColumnHeadersDefaultCellStyle.ForeColor          = Color.White;

            DGVContacts.ColumnHeadersDefaultCellStyle.Font               = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);

            DGVContacts.ColumnHeadersDefaultCellStyle.Alignment          = DataGridViewContentAlignment.MiddleLeft;

            DGVContacts.ColumnHeadersDefaultCellStyle.Padding            = new Padding(8, 0, 0, 0);

            DGVContacts.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(28, 32, 40);

            DGVContacts.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        }
        void Default_Rows_Style_Settings()
        {
            //==============================================================
            // تنسيق الصفوف الافتراضي
            // Default Rows Style Settings
            //==============================================================

            DGVContacts.DefaultCellStyle.BackColor          = Color.White;

            DGVContacts.DefaultCellStyle.ForeColor          =  Color.FromArgb(30, 30, 30);

            DGVContacts.DefaultCellStyle.Font               = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);

            DGVContacts.DefaultCellStyle.Alignment          = DataGridViewContentAlignment.MiddleLeft;

            DGVContacts.DefaultCellStyle.Padding            = new Padding(8, 0, 0, 0);

            DGVContacts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 103, 192);

            DGVContacts.DefaultCellStyle.SelectionForeColor = Color.White;
        }
        void Alternating_Rows_Style_Settings()
        {
            //==============================================================
            // تنسيق الصفوف البديلة
            // Alternating Rows Style Settings
            //==============================================================

            DGVContacts.AlternatingRowsDefaultCellStyle.BackColor          =  Color.White;

            DGVContacts.AlternatingRowsDefaultCellStyle.ForeColor          = Color.FromArgb(30, 30, 30);

            DGVContacts.AlternatingRowsDefaultCellStyle.Font               = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);

            DGVContacts.AlternatingRowsDefaultCellStyle.Alignment          =  DataGridViewContentAlignment.MiddleLeft;

            DGVContacts.AlternatingRowsDefaultCellStyle.Padding            = new Padding(8, 0, 0, 0);

            DGVContacts.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 103, 192);

            DGVContacts.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
        }
        void Row_Template_Settings()
        {
            //==============================================================
            // إعدادات ارتفاع الصفوف
            // Row Template Settings
            //==============================================================

            DGVContacts.RowTemplate.Height                = 46;

            DGVContacts.RowTemplate.DefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
        }
        void Columns_Size_Configuration()
        {
            //==============================================================
            // إعدادات أحجام الأعمدة
            // Columns Size Configuration
            //==============================================================

            if (DGVContacts.Columns["ContactID"] != null)
            {
                DGVContacts.Columns["ContactID"].FillWeight = 40;
                DGVContacts.Columns["ContactID"].MinimumWidth = 40;
                DGVContacts.Columns["ContactID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            }

            if (DGVContacts.Columns["FirstName"] != null)
            {
                DGVContacts.Columns["FirstName"].FillWeight   = 90;
                DGVContacts.Columns["FirstName"].MinimumWidth = 70;
            }

            if (DGVContacts.Columns["LastName"] != null)
            {
                DGVContacts.Columns["LastName"].FillWeight   = 90;
                DGVContacts.Columns["LastName"].MinimumWidth = 70;
            }

            if (DGVContacts.Columns["Email"] != null)
            {
                DGVContacts.Columns["Email"].FillWeight   = 140;
                DGVContacts.Columns["Email"].MinimumWidth = 100;
            }

            if (DGVContacts.Columns["Phone"] != null)
            {
                DGVContacts.Columns["Phone"].FillWeight   = 90;
                DGVContacts.Columns["Phone"].MinimumWidth = 70;
            }

            if (DGVContacts.Columns["Address"] != null)
            {
                DGVContacts.Columns["Address"].FillWeight   = 140;
                DGVContacts.Columns["Address"].MinimumWidth = 100;
            }

            if (DGVContacts.Columns["DateOfBirth"] != null)
            {
                DGVContacts.Columns["DateOfBirth"].FillWeight   = 110;
                DGVContacts.Columns["DateOfBirth"].MinimumWidth = 90;
            }

            if (DGVContacts.Columns["CountryID"] != null)
            {
                DGVContacts.Columns["CountryID"].FillWeight   = 40;
                DGVContacts.Columns["CountryID"].MinimumWidth = 40;
                DGVContacts.Columns["CountryID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            }

            if (DGVContacts.Columns["ImagePath"] != null)
            {
                DGVContacts.Columns["ImagePath"].FillWeight   = 160;
                DGVContacts.Columns["ImagePath"].MinimumWidth = 100;
            }
        }
        void Custom_Header_Paint_Area()
        {
            //==============================================================
            // رسم الجزء الفارغ من الهيدر
            // Custom Header Paint Area
            //==============================================================

            DGVContacts.Paint += (s, e) =>
            {
                if (DGVContacts.Columns.Count == 0) return;

                int lastRight = DGVContacts.GetCellDisplayRectangle(DGVContacts.Columns.Count - 1,-1,true).Right;

                if (lastRight < DGVContacts.ClientRectangle.Right)
                {
                    var brush = new SolidBrush(Color.FromArgb(28, 32, 40));

                    e.Graphics.FillRectangle(brush,lastRight,0,DGVContacts.ClientRectangle.Right - lastRight,DGVContacts.ColumnHeadersHeight);
                }
            };
        }
        void Dynamic_Height_Hide_ScrollBars()
        {
            //==============================================================
            // التحكم الديناميكي بالارتفاع وإخفاء أشرطة التمرير
            // Dynamic Height & Hide ScrollBars
            //==============================================================

            DGVContacts.DataBindingComplete += (s, e) =>
            {
                int rowsHeight     = DGVContacts.Rows.Count * DGVContacts.RowTemplate.Height;

               // DGVContacts.Height = DGVContacts.ColumnHeadersHeight + rowsHeight + 2;

                DGVContacts.ScrollBars = ScrollBars.None;
            };
        }
        void Resume_Layout_Apply_Changes()
        {
            //==============================================================
            // استئناف التخطيط وتطبيق التغييرات
            // Resume Layout & Apply Changes
            //==============================================================

            DGVContacts.ResumeLayout(true);
        }
       void SetupContactsDataGridView()
        {
            DataGridView_General_Behavior();
            ScrollBars_Settings();
            Borders_Grid_Lines_Settings();
            General_Background_Settings();
            Layout_Sizing_Settings();
            Header_General_Settings();
            Header_Cell_Style_Settings();
            Default_Rows_Style_Settings();
            Alternating_Rows_Style_Settings();
            Row_Template_Settings();
            Columns_Size_Configuration();
            Custom_Header_Paint_Area();
            Dynamic_Height_Hide_ScrollBars();
            Resume_Layout_Apply_Changes();
        }
        void DGV_Data_Source()
        {
            SetupContactsDataGridView();
            AllContacts            = clsContact.GetAllContacts();
            DGVContacts.DataSource = AllContacts;
        }
        void Appearance_Form() 
        {
            Setup_Half_ColoredForm();
            AutoSize_Form_To_DataGridView();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            DGV_Data_Source();
            Appearance_Form();
           
        }
        private void IsSearch()
        {
            string term = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(term)) { AllContacts.DefaultView.RowFilter = ""; return; }
         
            // منع البحث بالأرقام فقط
            if (int.TryParse(term, out _))
            {
                MessageBox.Show("Please Enter a Name, Not an ID.","Invalid Input",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            AllContacts.DefaultView.RowFilter = $"FirstName LIKE '%{term}%'";

            if (AllContacts.DefaultView.Count == 0)
            {
                MessageBox.Show("This Name Does Not Exist.","Not Found",MessageBoxButtons.OK,MessageBoxIcon.Information);

                AllContacts.DefaultView.RowFilter = "";
            }
        }
        private void Delete_Contact()
        {
            if (DGVContacts.CurrentRow == null)
            {
                MessageBox.Show("Please Select a Contact First.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            int ContactID = Convert.ToInt32(DGVContacts.CurrentRow.Cells["ContactID"].Value);

            DialogResult Result = MessageBox.Show("Are you sure you want to delete this contact?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (Result == DialogResult.No) return;

            if (clsContact.DeleteContact(ContactID))
            {
                MessageBox.Show("The contact has been deleted successfully.", "Delete Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DGV_Data_Source();
            }
            else
            {
                MessageBox.Show("The contact could not be deleted. Please try again.", "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Form_Two_Add()
        {
            clsContact Add_Contact = new clsContact();

            Form_Add_Update Frm = new Form_Add_Update(Add_Contact);

            if (Frm.ShowDialog() == DialogResult.OK) { DGV_Data_Source(); }
        }
        private void btnSearch_Click_2(object sender, EventArgs e)
        {
            IsSearch();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete_Contact();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form_Two_Add();
        }
        private void Form_Two_Edit_Update()
        {
            if (DGVContacts.CurrentRow == null)
            {
                MessageBox.Show("Please Select a Contact First.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ContactID = Convert.ToInt32(DGVContacts.CurrentRow.Cells["ContactID"].Value);

            clsContact Contact = clsContact.FindContacts(ContactID);

            if (Contact == null)
            {
                MessageBox.Show("Contact not found.", "Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Form_Add_Update Frm = new Form_Add_Update(Contact);

            if (Frm.ShowDialog() == DialogResult.OK) { DGV_Data_Source(); }
        }
        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            Form_Two_Edit_Update();
        }
    }
}
