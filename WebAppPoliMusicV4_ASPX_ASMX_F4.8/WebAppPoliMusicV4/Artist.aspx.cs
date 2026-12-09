using System;

namespace WebAppPoliMusicV4
{
    public partial class Artist : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
            }
        }

        /// <summary>Consume la operación Read() de WebServiceArtist.asmx.</summary>
        private void BindData()
        {
            try
            {
                ServiceReferenceArtist.Artist[] items = new ServiceReferenceArtist.WebServiceArtistSoapClient().Read();
                gridViewArtist.DataSource = items;
                gridViewArtist.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ServiceMessage.From(ex);
            }
        }
    }
}
