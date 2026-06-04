using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Project1
{
    public partial class categoriesForm : UserControl
    {
        string connection = @"Data Source=.\SQLEXPRESS;Initial Catalog=resturantsystem;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        public categoriesForm()
        {
            InitializeComponent();
            displayCategories();
        }

        private void categories_addBtn_Click(object sender, EventArgs e)
        {
            if (categories_category.Text == "" || categories_status.SelectedIndex == -1)
            {
                MessageBox.Show("Pmpty fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                using (SqlConnection connect = new SqlConnection(connection))
                {
                    connect.Open();

                    using (SqlCommand checkCat = new SqlCommand("SELECT COUNT(1) FROM categories WHERE category = @cat", connect))
                    {
                        checkCat.CommandTimeout = 60;
                        checkCat.Parameters.Add("@cat", SqlDbType.NVarChar, 200).Value = categories_category.Text.Trim();

                        int exists = Convert.ToInt32(checkCat.ExecuteScalar());

                        if (exists > 0)
                        {
                            MessageBox.Show(categories_category.Text.Trim() + " is exiting already", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            const string insertData = "INSERT INTO categories(category, status, date_created) VALUES(@cat, @status, @date)";

                            using (SqlCommand cmd = new SqlCommand(insertData, connect))
                            {
                                // cmd.CommandTimeout = 60;
                                cmd.Parameters.AddWithValue("@cat", categories_category.Text.Trim());
                                cmd.Parameters.AddWithValue("@status", categories_status.SelectedItem.ToString());

                                DateTime today = DateTime.Now;
                                cmd.Parameters.AddWithValue("@date", today);

                                cmd.ExecuteNonQuery();

                                MessageBox.Show("Added Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                clearFields();
                                displayCategories();
                            }
                        }
                    }
                }
            }
            displayCategories();
        }

        void clearFields()
        {
            categories_category.Clear();
            categories_status.SelectedIndex = -1;
            getID = 0;
        }
        private void categories_clearBtn_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void displayCategories()
        {
            categoriesList cData = new categoriesList();
            List<categoriesList> listData = cData.categoreiesListData();

            dataGridView1.DataSource = listData;
        }

        private int getID = 0;

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                getID = (int)row.Cells[0].Value;
                categories_category.Text = row.Cells[1].Value.ToString();
                categories_status.Text = row.Cells[2].Value.ToString();
            }
        }

        private void categories_updateBtn_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {
                MessageBox.Show("select a item first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
                if (MessageBox.Show("Are you sure you want to update this ID :(getID)?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();
                        string updateData = "UPDATE categories SET category=@cat, status=@status WHERE id=@id";
                        using (SqlCommand cmd = new SqlCommand(updateData, connect))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);
                            cmd.Parameters.AddWithValue("@cat", categories_category.Text.Trim());
                            cmd.Parameters.AddWithValue("@status", categories_status.SelectedItem.ToString());

                            cmd.ExecuteNonQuery();

                            clearFields();


                            MessageBox.Show("Updated Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        connect.Close();
                    }
                }
            }
            displayCategories();
        }

        private void categories_deleteBtn_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {
                MessageBox.Show("select a item first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
                if (MessageBox.Show("Are you sure you want to delete this ID :(getID)?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connect = new SqlConnection(connection))
                    {
                        connect.Open();
                        string updateData = "delete from categories WHERE id=@id";
                        using (SqlCommand cmd = new SqlCommand(updateData, connect))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);
                            //cmd.Parameters.AddWithValue("@cat", categories_category.Text.Trim());
                            //cmd.Parameters.AddWithValue("@status", categories_status.SelectedItem.ToString());

                            cmd.ExecuteNonQuery();

                            clearFields();


                            MessageBox.Show("Updated Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        connect.Close();
                    }
                }
            }
            displayCategories();
        }
    }
}
