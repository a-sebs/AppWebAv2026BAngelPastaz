using System;

namespace WebAppPoliMusicV4
{
    public partial class Album : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
            }
        }

        /// <summary>Consume la operación Read() de WebServiceAlbum.asmx.</summary>
        private void BindData()
        {
            try
            {
                ServiceReferenceAlbum.Album[] items = new ServiceReferenceAlbum.WebServiceAlbumSoapClient().Read();
                gridViewAlbum.DataSource = items;
                gridViewAlbum.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ServiceMessage.From(ex);
            }
        }
    }
}
