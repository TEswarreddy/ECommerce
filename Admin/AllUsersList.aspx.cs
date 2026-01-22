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
    public partial class AllUsersList : System.Web.UI.Page
    {
        IRepository<User> repository;
        protected void Page_Load(object sender, EventArgs e)
        {
            repository = new UserRepository();
        }

        protected void usersList_Load(object sender, EventArgs e)
        {
            IEnumerable<User> users = repository.GetAll();
            usersList.DataSource = users;
            usersList.DataBind();
        }
    }
}