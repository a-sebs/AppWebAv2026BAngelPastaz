using System;

namespace WebAppPoliMusicV4
{
    public partial class Users : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDataSet();
            }
        }

        /// <summary>Consume la operación ReadDataSet() de WebServiceUser.asmx.</summary>
        private void BindDataSet()
        {
            try
            {
                gridViewUser.DataSource = new ServiceReferenceUser.WebServiceUserSoapClient().ReadDataSet().Tables[0];
                gridViewUser.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ServiceMessage.From(ex);
            }
        }
    }
}
