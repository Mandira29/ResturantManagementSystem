namespace Project1
{
    partial class categoriesForm
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            categories_deleteBtn = new Button();
            categories_updateBtn = new Button();
            categories_clearBtn = new Button();
            categories_addBtn = new Button();
            categories_status = new ComboBox();
            categories_category = new TextBox();
            label4 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(categories_deleteBtn);
            panel1.Controls.Add(categories_updateBtn);
            panel1.Controls.Add(categories_clearBtn);
            panel1.Controls.Add(categories_addBtn);
            panel1.Controls.Add(categories_status);
            panel1.Controls.Add(categories_category);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(11, 9);
            panel1.Name = "panel1";
            panel1.Size = new Size(274, 759);
            panel1.TabIndex = 0;
            // 
            // categories_deleteBtn
            // 
            categories_deleteBtn.BackColor = Color.FromArgb(78, 52, 46);
            categories_deleteBtn.FlatAppearance.BorderSize = 0;
            categories_deleteBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 130, 98);
            categories_deleteBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 130, 98);
            categories_deleteBtn.FlatStyle = FlatStyle.Flat;
            categories_deleteBtn.ForeColor = Color.White;
            categories_deleteBtn.Location = new Point(150, 401);
            categories_deleteBtn.Name = "categories_deleteBtn";
            categories_deleteBtn.Size = new Size(111, 51);
            categories_deleteBtn.TabIndex = 9;
            categories_deleteBtn.Text = "DELETE";
            categories_deleteBtn.UseVisualStyleBackColor = false;
            categories_deleteBtn.Click += categories_deleteBtn_Click;
            // 
            // categories_updateBtn
            // 
            categories_updateBtn.BackColor = Color.FromArgb(78, 52, 46);
            categories_updateBtn.FlatAppearance.BorderSize = 0;
            categories_updateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 130, 98);
            categories_updateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 130, 98);
            categories_updateBtn.FlatStyle = FlatStyle.Flat;
            categories_updateBtn.ForeColor = Color.White;
            categories_updateBtn.Location = new Point(150, 308);
            categories_updateBtn.Name = "categories_updateBtn";
            categories_updateBtn.Size = new Size(111, 51);
            categories_updateBtn.TabIndex = 8;
            categories_updateBtn.Text = "UPDATE";
            categories_updateBtn.UseVisualStyleBackColor = false;
            categories_updateBtn.Click += categories_updateBtn_Click;
            // 
            // categories_clearBtn
            // 
            categories_clearBtn.BackColor = Color.FromArgb(78, 52, 46);
            categories_clearBtn.FlatAppearance.BorderSize = 0;
            categories_clearBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 130, 98);
            categories_clearBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 130, 98);
            categories_clearBtn.FlatStyle = FlatStyle.Flat;
            categories_clearBtn.ForeColor = Color.White;
            categories_clearBtn.Location = new Point(12, 401);
            categories_clearBtn.Name = "categories_clearBtn";
            categories_clearBtn.Size = new Size(111, 51);
            categories_clearBtn.TabIndex = 7;
            categories_clearBtn.Text = "CLEAR";
            categories_clearBtn.UseVisualStyleBackColor = false;
            categories_clearBtn.Click += categories_clearBtn_Click;
            // 
            // categories_addBtn
            // 
            categories_addBtn.BackColor = Color.FromArgb(78, 52, 46);
            categories_addBtn.FlatAppearance.BorderSize = 0;
            categories_addBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 130, 98);
            categories_addBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 130, 98);
            categories_addBtn.FlatStyle = FlatStyle.Flat;
            categories_addBtn.ForeColor = Color.White;
            categories_addBtn.Location = new Point(12, 308);
            categories_addBtn.Name = "categories_addBtn";
            categories_addBtn.Size = new Size(111, 51);
            categories_addBtn.TabIndex = 6;
            categories_addBtn.Text = "ADD";
            categories_addBtn.UseVisualStyleBackColor = false;
            categories_addBtn.Click += categories_addBtn_Click;
            // 
            // categories_status
            // 
            categories_status.FormattingEnabled = true;
            categories_status.Items.AddRange(new object[] { "Active", "Inactive" });
            categories_status.Location = new Point(12, 177);
            categories_status.Name = "categories_status";
            categories_status.Size = new Size(249, 28);
            categories_status.TabIndex = 5;
            // 
            // categories_category
            // 
            categories_category.Location = new Point(12, 71);
            categories_category.Name = "categories_category";
            categories_category.Size = new Size(249, 27);
            categories_category.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 3;
            label4.Text = "Status";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 35);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 1;
            label2.Text = "Category";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(301, 9);
            panel2.Name = "panel2";
            panel2.Size = new Size(839, 759);
            panel2.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(78, 52, 46);
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(16, 35);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(816, 700);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 10);
            label1.Name = "label1";
            label1.Size = new Size(102, 20);
            label1.TabIndex = 0;
            label1.Text = "All Categories";
            // 
            // categoriesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "categoriesForm";
            Size = new Size(1157, 786);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private DataGridView dataGridView1;
        private ComboBox categories_status;
        private TextBox categories_category;
        private Label label4;
        private Button categories_deleteBtn;
        private Button categories_updateBtn;
        private Button categories_clearBtn;
        private Button categories_addBtn;
    }
}
