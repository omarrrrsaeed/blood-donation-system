using BloodBankManagementSystem.BLL;
using BloodBankManagementSystem.DAL;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BloodBankManagementSystem.UI
{
    public partial class frmDonors : Form
    {
        public frmDonors()
        {
            InitializeComponent();
        }

        // Objects
        donorBLL d = new donorBLL();
        donorDAL dal = new donorDAL();
        userDAL udal = new userDAL();

        // Global Variables
        string imageName = "no-image.jpg";
        string sourcePath = "";
        string destinationPath = "";
        string rowHeaderImage = "no-image.jpg";

        // Form Load
        private void frmDonors_Load(object sender, EventArgs e)
        {
            LoadData();

            txtDonorID.ReadOnly = true;

            pictureBoxProfilePicture.SizeMode = PictureBoxSizeMode.StretchImage;

            string path = Application.StartupPath.Substring(0, Application.StartupPath.Length - 10);
            string imagePath = path + "\\images\\no-image.jpg";

            if (File.Exists(imagePath))
            {
                LoadImage(imagePath);
            }
        }

        // Load All Data
        private void LoadData()
        {
            DataTable dt = dal.Select();

            dgvDonors.DataSource = null;
            dgvDonors.Columns.Clear();

            dgvDonors.AutoGenerateColumns = true;
            dgvDonors.DataSource = dt;

            dgvDonors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonors.AllowUserToAddRows = false;
            dgvDonors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonors.MultiSelect = false;
            dgvDonors.RowHeadersVisible = true;
        }

        // Load Image
        private void LoadImage(string path)
        {
            try
            {
                if (pictureBoxProfilePicture.Image != null)
                {
                    pictureBoxProfilePicture.Image.Dispose();
                    pictureBoxProfilePicture.Image = null;
                }

                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    pictureBoxProfilePicture.Image = Image.FromStream(fs);
                }
            }
            catch
            {
                pictureBoxProfilePicture.Image = null;
            }
        }

        // Close Form
        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        // Add Donor
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                d.first_name = txtFirstName.Text;
                d.last_name = txtLastName.Text;
                d.email = txtEmail.Text;
                d.gender = cmbGender.Text;
                d.blood_group = cmbBloodGroup.Text;
                d.contact = txtContact.Text;
                d.address = txtAddress.Text;
                d.added_date = DateTime.Now;

                string loggedInUser = frmLogin.loggedInUser;
                userBLL usr = udal.GetIDFromUsername(loggedInUser);

                d.added_by = usr.user_id;
                d.image_name = imageName;

                // Upload Image
                if (imageName != "no-image.jpg" && sourcePath != "")
                {
                    File.Copy(sourcePath, destinationPath, true);
                }

                bool isSuccess = dal.Insert(d);

                if (isSuccess)
                {
                    MessageBox.Show("Donor Added Successfully");
                    LoadData();
                    Clear();
                }
                else
                {
                    MessageBox.Show("Failed To Add Donor");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Update Donor
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDonorID.Text == "")
                {
                    MessageBox.Show("Please Select Donor First");
                    return;
                }

                d.donor_id = Convert.ToInt32(txtDonorID.Text);

                d.first_name = txtFirstName.Text;
                d.last_name = txtLastName.Text;
                d.email = txtEmail.Text;
                d.gender = cmbGender.Text;
                d.blood_group = cmbBloodGroup.Text;
                d.contact = txtContact.Text;
                d.address = txtAddress.Text;

                string loggedInUser = frmLogin.loggedInUser;
                userBLL usr = udal.GetIDFromUsername(loggedInUser);

                d.added_by = usr.user_id;
                d.image_name = imageName;

                // Upload New Image
                if (imageName != "no-image.jpg" && sourcePath != "")
                {
                    File.Copy(sourcePath, destinationPath, true);
                }

                bool isSuccess = dal.Update(d);

                if (isSuccess)
                {
                    MessageBox.Show("Donor Updated Successfully");
                    LoadData();
                    Clear();
                }
                else
                {
                    MessageBox.Show("Failed To Update Donor");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Delete Donor
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDonorID.Text == "")
                {
                    MessageBox.Show("Please Select Donor First");
                    return;
                }

                d.donor_id = Convert.ToInt32(txtDonorID.Text);

                bool isSuccess = dal.Delete(d);

                if (isSuccess)
                {
                    MessageBox.Show("Donor Deleted Successfully");
                    LoadData();
                    Clear();
                }
                else
                {
                    MessageBox.Show("Failed To Delete Donor");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Select Row
        private void dgvDonors_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                int rowIndex = e.RowIndex;

                txtDonorID.Text = dgvDonors.Rows[rowIndex].Cells[0].Value.ToString();
                txtFirstName.Text = dgvDonors.Rows[rowIndex].Cells[1].Value.ToString();
                txtLastName.Text = dgvDonors.Rows[rowIndex].Cells[2].Value.ToString();
                txtEmail.Text = dgvDonors.Rows[rowIndex].Cells[3].Value.ToString();
                txtContact.Text = dgvDonors.Rows[rowIndex].Cells[4].Value.ToString();
                cmbGender.Text = dgvDonors.Rows[rowIndex].Cells[5].Value.ToString();
                txtAddress.Text = dgvDonors.Rows[rowIndex].Cells[6].Value.ToString();
                cmbBloodGroup.Text = dgvDonors.Rows[rowIndex].Cells[7].Value.ToString();

                if (dgvDonors.Rows[rowIndex].Cells.Count > 9 &&
                    dgvDonors.Rows[rowIndex].Cells[9].Value != null)
                {
                    imageName = dgvDonors.Rows[rowIndex].Cells[9].Value.ToString();
                }
                else
                {
                    imageName = "no-image.jpg";
                }

                rowHeaderImage = imageName;

                string path = Application.StartupPath.Substring(0, Application.StartupPath.Length - 10);
                string imagePath = path + "\\images\\" + imageName;

                if (File.Exists(imagePath))
                {
                    LoadImage(imagePath);
                }
            }
            catch
            {
                MessageBox.Show("Error Loading Data");
            }
        }

        // Select Image
        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();

            open.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";

            if (open.ShowDialog() == DialogResult.OK)
            {
                LoadImage(open.FileName);

                string ext = Path.GetExtension(open.FileName);
                string name = Path.GetFileNameWithoutExtension(open.FileName);

                Guid g = Guid.NewGuid();

                imageName = "BloodBank_" + name + "_" + g + ext;

                sourcePath = open.FileName;

                string path = Application.StartupPath.Substring(0, Application.StartupPath.Length - 10);

                destinationPath = path + "\\images\\" + imageName;
            }
        }

        // Search
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keywords = txtSearch.Text;

            if (keywords != "")
            {
                DataTable dt = dal.Search(keywords);
                dgvDonors.DataSource = dt;
            }
            else
            {
                LoadData();
            }
        }

        // Clear Button
        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        // Clear Method
        public void Clear()
        {
            txtDonorID.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtEmail.Text = "";
            txtContact.Text = "";
            txtAddress.Text = "";

            cmbGender.SelectedIndex = -1;
            cmbBloodGroup.SelectedIndex = -1;

            imageName = "no-image.jpg";
            sourcePath = "";
            destinationPath = "";
            rowHeaderImage = "no-image.jpg";

            string path = Application.StartupPath.Substring(0, Application.StartupPath.Length - 10);
            string imagePath = path + "\\images\\no-image.jpg";

            if (File.Exists(imagePath))
            {
                LoadImage(imagePath);
            }
            else
            {
                pictureBoxProfilePicture.Image = null;
            }
        }
    }
}