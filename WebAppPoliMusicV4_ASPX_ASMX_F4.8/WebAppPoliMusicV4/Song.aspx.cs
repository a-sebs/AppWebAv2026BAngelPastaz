using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.UI;
using Newtonsoft.Json;
using WebAppPoliMusicV4.Models;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Llamada al servicio REST + XML (asíncrona, se completa antes de renderizar la página)
                RegisterAsyncTask(new PageAsyncTask(LoadSongsRestXml));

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

        /// <summary>Consume la WebAPI REST (GET api/song) y llena el grid gridViewSongRestXml.</summary>
        private async Task LoadSongsRestXml()
        {
            string apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"].ToString();
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(apiSongUrl);
                    response.EnsureSuccessStatusCode();
                    string json = await response.Content.ReadAsStringAsync();
                    var songs = JsonConvert.DeserializeObject<List<SongModel>>(json);
                    gridViewSongRestXml.DataSource = songs;
                    gridViewSongRestXml.DataBind();
                }
                catch (Exception ex)
                {
                    lblMessageRest.Text = "No se pudo contactar la WebAPI REST (" + apiSongUrl + "): " + ex.Message;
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
