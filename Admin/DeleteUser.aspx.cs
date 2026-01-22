using ECommerce.DataLayer.Entities;
using ECommerce.DataLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ECommerce.Admin
{
    public partial class DeleteUser : System.Web.UI.Page
    {
        IRepository<User> repository;
        protected void Page_Load(object sender, EventArgs e)
        {
            repository =new UserRepository();
        }

        protected void search_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(searchId.Text);
            User user=repository.GetByID(id);
            List<User> users = new List<User>();
            users.Add(user);
            if (users.Count>0)
            {
                searchResult.DataSource = users;
                searchResult.DataBind();
                if (repository.Delete(id))
                {
                    finalResult.Text = "Success fully Deleted...";
                }
                else
                {
                    finalResult.Text = "Error .. Please Try again";
                }
                
            }
            else
            {
                searchResult.DataSource = null;
                finalResult.Text = "Invalid UserId";
            }
        }
    }
}