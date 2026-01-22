using ECommerce.DataLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ECommerce.DataLayer.Entities; 

namespace ECommerce.Admin
{
    public partial class AddNewUser : System.Web.UI.Page
    {
        IRepository<User> repository;
        protected void Page_Load(object sender, EventArgs e)
        {
            repository = new UserRepository();
        }

        protected void addButton_Click(object sender, EventArgs e)
        {
            User user = new User();
            user.Name = txtName.Text;
            user.Email = txtEmail.Text;
            user.DOB = Convert.ToDateTime(dob.Text);
            user.Gender = gender.Text;
            user.Password = txtpassword.Text;
            user.RoleID = Convert.ToInt16(role.Text);
            user.Mobile = txtMobile.Text;
            User savedUser = repository.Add(user);

            result.Text = "Name: " + savedUser.Name + "<br/>"
                + "Email: " + savedUser.Email + "<br/>"
                + "DOB: " + Convert.ToString(savedUser.DOB) + "<br />"
                + "Gender: " + savedUser.Gender + "<br />"
                + "Password: " + savedUser.Password + "<br />"
                + "Mobile number: " + savedUser.Mobile + "<br/><br/>"
                + "successfully added....";


        }
    }
}