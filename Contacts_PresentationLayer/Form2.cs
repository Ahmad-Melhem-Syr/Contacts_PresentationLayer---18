using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Contacts_PresentationLayer
{
    public partial class Form_Add_Update : Form
    {
        enum enMode { AddNewMode = 0 , UpdateMode  = 1 }

        private clsContact _Contact;
        private DataTable  _DTCountries;
        private bool       _isLoaded = false;
        public Form_Add_Update(clsContact Contact)
        {
            InitializeComponent(); _Contact = Contact;
            this.Load         += Form_Add_Update_Load;
            btnRemove.Visible  = false;
            
            UpdateFormTitle();
            txt_KeyPress();
           
        }
        private void Form_Add_Update_Load(object sender, EventArgs e)
        {
            LoadCountries();

            cbCountry.DropDownStyle = ComboBoxStyle.DropDownList;

            _isLoaded = true;

            if (cbCountry.Items.Count > 0) cbCountry.SelectedIndex = 0;
        }
        private void txt_KeyPress()
        {
            txtFirstName.KeyPress += txtOnlyLetters_KeyPress;
            txtLastName.KeyPress  += txtOnlyLetters_KeyPress;
           // txtEmail.KeyPress     += txtOnlyLetters_KeyPress;
            txtPhone.KeyPress     += txtOnlyNumbers_KeyPress;
            txtAddress.KeyPress   += txtOnlyLetters_KeyPress;
           
        }
        private void txtOnlyLetters_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ') { e.Handled = true; }
        }
        private void txtOnlyNumbers_KeyPress(object sender, KeyPressEventArgs e)
        {
            // يسمح بالأرقام + backspace فقط
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) {e.Handled = true;}
        }
        private void UpdateFormTitle()
        {
            if (_Contact._Mode == clsContact._enMode.AddNewMode)
            {
                lblContact.Text = "Add New Contact";
            }
            else
            {
                lblContact.Text = "Update Contact";
            }
        }
        private void LoadCountries()
        {
            _DTCountries = clsCountries.ListCountry();

            cbCountry.DataSource    = _DTCountries;
            cbCountry.DisplayMember = "CountryName";
            cbCountry.ValueMember   = "CountryID";
        }
        private void LoadContactDataFromControls()
        {
            _Contact.FirstName   = txtFirstName.Text;
            _Contact.LastName    = txtLastName.Text;
            _Contact.Email       = txtEmail.Text;
            _Contact.Phone       = txtPhone.Text;
            _Contact.Address     = txtAddress.Text;
            _Contact.DateOfBirth = dtDateOfBirth.Value;
            _Contact.CountryID   = Convert.ToInt32(cbCountry.SelectedValue);
           

            DataRowView row = cbCountry.SelectedItem as DataRowView;

            if (row != null)
            {
                _Contact.Code      = row["Code"].ToString();
                _Contact.PhoneCode = row["PhoneCode"].ToString();
            }
            if (pbImagePath.Image != null) { _Contact.ImagePath = pbImagePath.ImageLocation; } else { _Contact.ImagePath = ""; }
        }
        private bool ValidateStringFields()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Last name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLastName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Email is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAddress.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Phone number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPhone.Focus();
                return false;
            }

            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!ValidateStringFields()) return;

            LoadContactDataFromControls();

            if (_Contact.Save())
            {
                MessageBox.Show("The contact has been saved successfully.", "Save Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("The contact could not be saved. Please try again.", "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Set_Image()
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Title  = "Select Contact Image";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // عرض الصورة في PictureBox
                pbImagePath.Image = Image.FromFile(ofd.FileName);

                // حفظ المسار في object
                _Contact.ImagePath = ofd.FileName;
            }

            btnRemove.Visible = true;
        }
        private void Remove()
        {
            pbImagePath.Image         = null;
            pbImagePath.ImageLocation = null;
            _Contact.ImagePath        = "";
            btnRemove.Visible         = false;
            pbImagePath.Image         = Properties.Resources.Maneger;
        }
        private void Events()
        {
            if (!_isLoaded) return;

            DataRowView row = cbCountry.SelectedItem as DataRowView;

            if (row == null) return;

            cbCode.Text      = row["Code"].ToString();
            cbPhoneCode.Text = row["PhoneCode"].ToString();

        }
        private void btnSetImage_Click(object sender, EventArgs e)
        {
            Set_Image();
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            Remove();
        }
        private void btnColse_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            Events();
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
