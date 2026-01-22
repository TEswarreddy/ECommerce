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
    public partial class SearchUserByName : System.Web.UI.Page
    {
        IRepository<User> repository;
        protected void Page_Load(object sender, EventArgs e)
        {
            repository = new UserRepository();
        }

        protected void search_Click(object sender, EventArgs e)
        {
            string name = searchName.Text;
            IEnumerable<User> user = repository.GetByName(name);
            if (user != null)
            {
                searchResult.DataSource = user;
                searchResult.DataBind();
            }
            else
            {
                searchResult.DataSource = null;
                searchResult.DataBind();
            }
        }
    }
}