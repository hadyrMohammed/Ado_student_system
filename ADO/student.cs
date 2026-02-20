using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ADO
{
    public partial class student : Form

    {
        int id = 0;
        public student()
        {
            InitializeComponent();
        }

        /*
         * microsoft.data.sql client
         */
        private void student_Load(object sender, EventArgs e)
        {
            getData();
        }
        private void getData()
        {
            //1-define connection 
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=.;Initial Catalog=student;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

            //2-define command
            SqlCommand cmd = new SqlCommand();
            SqlCommand cmd2 = new SqlCommand("select * from depart", con);
            cmd.CommandText = "select * from info";
            cmd.CommandType = CommandType.Text;
            cmd.Connection = con;

            //3- open connection
            con.Open();

            //4-execute 
            SqlDataReader cmm = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(cmm);

            //5-data binding
            DGV.DataSource = dt;
            cmm.Close();

            SqlDataReader cmm2 = cmd2.ExecuteReader();
            DataTable dt2 = new DataTable();
            dt2.Load(cmm2);
            department.DataSource = dt2;
            department.DisplayMember = "department";
            department.ValueMember = "id";
            //6-close connecton
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1 - define connection
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=student;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
            //2-define command
            SqlCommand cmd = new SqlCommand("insert into info (name, age, Did, gpa) values(@name , @age , @Did , @gpa)", con);
            cmd.Parameters.AddWithValue("@name", name.Text);
            cmd.Parameters.AddWithValue("@age", age.Text);
            cmd.Parameters.AddWithValue("@Did", department.SelectedValue);
            cmd.Parameters.AddWithValue("@gpa", gpa.Text);
            //3-openconnection
            con.Open();
            //4-execute connection
            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                MessageBox.Show("student added successfully");
                name.Text = age.Text = gpa.Text = string.Empty;
                getData();
            }
            //5-close connection
            con.Close();
        }

        private void DGV_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var data = DGV.SelectedRows[0];
            name.Text = data.Cells[1].Value.ToString();
            id = Convert.ToInt32(data.Cells[0].Value);
            age.Text = data.Cells[2].Value.ToString();
            department.SelectedValue = data.Cells[3].Value;
            gpa.Text = data.Cells[4].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1 - define connection
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=student;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
            //2-define command
            SqlCommand cmd = new SqlCommand("update info set name = @name , age = @age , gpa = @gpa ,Did = @Did where id = @id" , con);
            cmd.Parameters.AddWithValue("@name", name.Text);
            cmd.Parameters.AddWithValue("@id" ,id);
            cmd.Parameters.AddWithValue("@age", age.Text);
            cmd.Parameters.AddWithValue("@Did", department.SelectedValue);
            cmd.Parameters.AddWithValue("@gpa", gpa.Text);
            //3-openconnection
            con.Open();
            //4-execute connection
            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                MessageBox.Show("student updated successfully");
                name.Text = age.Text = gpa.Text = string.Empty;
                getData();
            }
            //5-close connection
            con.Close();
        }
    }
}
