using BloodBankManagementSystem.BLL;
using BloodBankManagementSystem.DAL;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BloodBankManagementSystem.UI
{
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();
        }

        // Create Objects
        userBLL u = new userBLL();
        userDAL dal = new userDAL();

        string imageName = "no-image.jpg";
        string sourcePath = "";
        string destinationPath = "";

        // Store selected row image
        string rowHeaderImage = "no-image.jpg";

        // FORM LOAD
        private void frmUsers_Load(object sender, EventArgs e)
        {
            LoadData();

            // User ID Auto Generated From Database
            txtUserID.ReadOnly = true;

            // Create images folder if not exists
            string imagesFolder = Path.Combine(Application.StartupPath, "images");

            if (!Directory.Exists(imagesFolder))
            {
                Directory.CreateDirectory(imagesFolder);
            }
        }

        // LOAD DATA
        public void LoadData()
        {
            DataTable dt = dal.Select();
            dgvUsers.DataSource = dt;
        }

        // CLEAR
        public void Clear()
        {
            txtUserID.Text = "";
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtContact.Text = "";
            txtAddress.Text = "";

            imageName = "no-image.jpg";
            sourcePath = "";
            destinationPath = "";
            rowHeaderImage = "no-image.jpg";

            string defaultImage = Path.Combine(Application.StartupPath, "images", "no-image.jpg");

            if (File.Exists(defaultImage))
            {
                if (pictureBoxProfilePicture.Image != null)
                {
                    pictureBoxProfilePicture.Image.Dispose();
                    pictureBoxProfilePicture.Image = null;
                }

                using (FileStream fs = new FileStream(defaultImage, FileMode.Open, FileAccess.Read))
                {
                    pictureBoxProfilePicture.Image = Image.FromStream(fs);
                }
            }
        }

        // CLOSE
        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        // ADD USER
        private void btnAdd_Click(object sender, EventArgs e)
        {
            u.full_name = txtFullName.Text;
            u.email = txtEmail.Text;
            u.username = txtUsername.Text;
            u.password = txtPassword.Text;
            u.contact = txtContact.Text;
            u.address = txtAddress.Text;
            u.added_date = DateTime.Now;
            u.image_name = imageName;

            try
            {
                // Copy Image
                if (imageName != "no-image.jpg")
                {
                    if (!string.IsNullOrEmpty(sourcePath) &&
                        !string.IsNullOrEmpty(destinationPath))
                    {
                        if (sourcePath != destinationPath)
                        {
                            File.Copy(sourcePath, destinationPath, true);
                        }
                    }
                }

                bool success = dal.Insert(u);

                if (success)
                {
                    MessageBox.Show("User Added Successfully.");

                    LoadData();
                    Clear();
                }
                else
                {
                    MessageBox.Show("Failed to Add User.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // UPDATE USER
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtUserID.Text, out id))
            {
                MessageBox.Show("Please Select User First.");
                return;
            }

            u.user_id = id;
            u.full_name = txtFullName.Text;
            u.email = txtEmail.Text;
            u.username = txtUsername.Text;
            u.password = txtPassword.Text;
            u.contact = txtContact.Text;
            u.address = txtAddress.Text;
            u.added_date = DateTime.Now;
            u.image_name = imageName;

            try
            {
                // Upload New Image
                if (imageName != "no-image.jpg")
                {
                    if (!string.IsNullOrEmpty(sourcePath) &&
                        !string.IsNullOrEmpty(destinationPath))
                    {
                        if (sourcePath != destinationPath)
                        {
                            File.Copy(sourcePath, destinationPath, true);
                        }
                    }
                }

                bool success = dal.Update(u);

                if (success)
                {
                    // Delete old image if changed
                    if (rowHeaderImage != "no-image.jpg" &&
                        rowHeaderImage != imageName)
                    {
                        string oldImagePath = Path.Combine(
                            Application.StartupPath,
                            "images",
                            rowHeaderImage
                        );

                        if (pictureBoxProfilePicture.Image != null)
                        {
                            pictureBoxProfilePicture.Image.Dispose();
                            pictureBoxProfilePicture.Image = null;
                        }

                        GC.Collect();
                        GC.WaitForPendingFinalizers();

                        if (File.Exists(oldImagePath))
                        {
                            File.Delete(oldImagePath);
                        }
                    }

                    MessageBox.Show("User Updated Successfully.");

                    LoadData();
                    Clear();
                }
                else
                {
                    MessageBox.Show("Failed to Update User.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // DELETE USER
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtUserID.Text, out id))
            {
                MessageBox.Show("Please Select User First.");
                return;
            }

            u.user_id = id;

            try
            {
                bool success = dal.Delete(u);

                if (success)
                {
                    // Delete Image
                    if (rowHeaderImage != "no-image.jpg")
                    {
                        string imagePath = Path.Combine(
                            Application.StartupPath,
                            "images",
                            rowHeaderImage
                        );

                        if (pictureBoxProfilePicture.Image != null)
                        {
                            pictureBoxProfilePicture.Image.Dispose();
                            pictureBoxProfilePicture.Image = null;
                        }

                        GC.Collect();
                        GC.WaitForPendingFinalizers();

                        if (File.Exists(imagePath))
                        {
                            File.Delete(imagePath);
                        }
                    }

                    MessageBox.Show("User Deleted Successfully.");

                    LoadData();
                    Clear();
                }
                else
                {
                    MessageBox.Show("Failed to Delete User.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        // SELECT IMAGE
        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();

            open.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.gif)|*.jpg;*.jpeg;*.png;*.gif";

            if (open.ShowDialog() == DialogResult.OK)
            {
                if (open.CheckFileExists)
                {
                    // Dispose old image first
                    if (pictureBoxProfilePicture.Image != null)
                    {
                        pictureBoxProfilePicture.Image.Dispose();
                        pictureBoxProfilePicture.Image = null;
                    }

                    using (FileStream fs = new FileStream(open.FileName, FileMode.Open, FileAccess.Read))
                    {
                        pictureBoxProfilePicture.Image = Image.FromStream(fs);
                    }

                    // Extension
                    string ext = Path.GetExtension(open.FileName);

                    // Random Number
                    Random random = new Random();
                    int randInt = random.Next(0, 100000);

                    // New Image Name
                    imageName = "Blood_Bank_MS_" + randInt + ext;

                    // Source Path
                    sourcePath = open.FileName;

                    // Images Folder
                    string imagesFolder = Path.Combine(Application.StartupPath, "images");

                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }

                    // Destination Path
                    destinationPath = Path.Combine(imagesFolder, imageName);
                }
            }
        }

        // DATAGRID CLICK
        private void dgvUsers_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int rowIndex = e.RowIndex;

            txtUserID.Text = dgvUsers.Rows[rowIndex].Cells[0].Value?.ToString();
            txtUsername.Text = dgvUsers.Rows[rowIndex].Cells[1].Value?.ToString();
            txtEmail.Text = dgvUsers.Rows[rowIndex].Cells[2].Value?.ToString();
            txtPassword.Text = dgvUsers.Rows[rowIndex].Cells[3].Value?.ToString();
            txtFullName.Text = dgvUsers.Rows[rowIndex].Cells[4].Value?.ToString();
            txtContact.Text = dgvUsers.Rows[rowIndex].Cells[5].Value?.ToString();
            txtAddress.Text = dgvUsers.Rows[rowIndex].Cells[6].Value?.ToString();

            imageName = dgvUsers.Rows[rowIndex].Cells[8].Value?.ToString()
                        ?? "no-image.jpg";

            rowHeaderImage = imageName;

            string imagePath = Path.Combine(
                Application.StartupPath,
                "images",
                imageName
            );

            try
            {
                if (pictureBoxProfilePicture.Image != null)
                {
                    pictureBoxProfilePicture.Image.Dispose();
                    pictureBoxProfilePicture.Image = null;
                }

                if (File.Exists(imagePath))
                {
                    using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    {
                        pictureBoxProfilePicture.Image = Image.FromStream(fs);
                    }
                }
                else
                {
                    string defaultImage = Path.Combine(
                        Application.StartupPath,
                        "images",
                        "no-image.jpg"
                    );

                    if (File.Exists(defaultImage))
                    {
                        using (FileStream fs = new FileStream(defaultImage, FileMode.Open, FileAccess.Read))
                        {
                            pictureBoxProfilePicture.Image = Image.FromStream(fs);
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("Unable to Load Image.");
            }
        }

        // SEARCH
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keywords = txtSearch.Text;

            if (!string.IsNullOrWhiteSpace(keywords))
            {
                DataTable dt = dal.Search(keywords);
                dgvUsers.DataSource = dt;
            }
            else
            {
                LoadData();
            }
        }
    }
}