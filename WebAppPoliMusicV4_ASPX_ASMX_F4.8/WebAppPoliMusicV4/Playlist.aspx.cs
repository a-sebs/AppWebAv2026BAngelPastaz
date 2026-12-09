using System;

namespace WebAppPoliMusicV4
{
    public partial class Playlist : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDataSet();
            }
        }

        /// <summary>Consume la operación ReadDataSet() de WebServicePlaylist.asmx.</summary>
        private void BindDataSet()
        {
            try
            {
                gridViewPlaylist.DataSource = new ServiceReferencePlaylist.WebServicePlaylistSoapClient().ReadDataSet().Tables[0];
                gridViewPlaylist.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ServiceMessage.From(ex);
            }
        }
    }
}
