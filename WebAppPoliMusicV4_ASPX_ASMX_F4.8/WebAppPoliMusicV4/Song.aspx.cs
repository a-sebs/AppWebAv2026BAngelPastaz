using System;
using System.Data;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    BindData();
                    BindDataSet();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = ServiceMessage.From(ex);
                }
            }
        }

        /// <summary>Consume la operación Read(), que devuelve un arreglo de objetos Song.</summary>
        private void BindData()
        {
            ServiceReferenceSong.Song[] songs = new ServiceReferenceSong.WebServiceSongSoapClient().Read();
            if (songs != null && songs.Length > 0)
            {
                gridViewSong.DataSource = songs;
                gridViewSong.DataBind();
            }
        }

        /// <summary>Consume la operación ReadDataSet(), que devuelve un DataSet.</summary>
        private void BindDataSet()
        {
            DataTable dtSong = new ServiceReferenceSong.WebServiceSongSoapClient().ReadDataSet().Tables[0];
            if (dtSong != null && dtSong.Rows.Count > 0)
            {
                gridViewSong1.DataSource = dtSong;
                gridViewSong1.DataBind();
            }
        }
    }
}
