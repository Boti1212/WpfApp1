
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NetworkHelper;

namespace HBFitnesz
{
    public partial class MainWindow : Window
    {
        string HBurl = "http://localhost:3000";

        List<HBSportolo> HBSportolista = new List<HBSportolo>();
        List<HBEdzes> HBEdzeseklista = new List<HBEdzes>();

        public MainWindow()
        {
            InitializeComponent();

            HBBT_sportoloRogzit.Click += HBBT_sportoloRogzit_Click;
            HBBT_sportoloModositas.Click += HBBT_sportoloModositas_Click;
            HBBT_sportoloTorles.Click += HBBT_sportoloTorles_Click;

            HBBT_edzesRogzit.Click += HBBT_edzesRogzit_Click;
            HBBT_edzesModositas.Click += HBBT_edzesModositas_Click;
            HBBT_edzesTorles.Click += HBBT_edzesTorles_Click;

            HBDG_sportoloTablazat.SelectionChanged +=
                HBDG_sportoloTablazat_SelectionChanged;

            HBDG_edzesTablazat.SelectionChanged +=
                HBDG_edzesTablazat_SelectionChanged;

            HBAdatokBetoltese();
        }

        // ADATOK BETÖLTÉSE
        private void HBAdatokBetoltese()
        {
            try
            {
                HBSportolista = Backend.GET(HBurl + "/sportolok")
                    .Send()
                    .As<List<HBSportolo>>();

                HBEdzeseklista = Backend.GET(HBurl + "/edzesek_reszletes")
                    .Send()
                    .As<List<HBEdzes>>();

                HBTablakFrissitese();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba az adatok betöltésekor: " + ex.Message);
            }
        }

        // TÁBLÁZATOK FRISSÍTÉSE
        private void HBTablakFrissitese()
        {
            HBDG_sportoloTablazat.ItemsSource = null;
            HBDG_sportoloTablazat.ItemsSource = HBSportolista;

            HBDG_edzesTablazat.ItemsSource = null;
            HBDG_edzesTablazat.ItemsSource = HBEdzeseklista;

            HBCB_sportolo.ItemsSource = null;
            HBCB_sportolo.ItemsSource = HBSportolista;
        }

        // SPORTOLÓ KIVÁLASZTÁSA
        private void HBDG_sportoloTablazat_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            HBSportolo sportolo =
                HBDG_sportoloTablazat.SelectedItem as HBSportolo;

            if (sportolo != null)
            {
                HBTB_nev.Text = sportolo.nev;
                HBTB_email.Text = sportolo.email;

                if (DateTime.TryParse(sportolo.szuletesi_datum, out DateTime datum))
                    HBDP_szulDatum.SelectedDate = datum;
            }
        }

        // EDZÉS KIVÁLASZTÁSA
        private void HBDG_edzesTablazat_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            HBEdzes edzes =
                HBDG_edzesTablazat.SelectedItem as HBEdzes;

            if (edzes != null)
            {
                if (DateTime.TryParse(edzes.edzes_datum, out DateTime datum))
                    HBDP_edzesdatum.SelectedDate = datum;

                HBTB_idotartam.Text = edzes.idotartam.ToString();
                HBTB_kaloria.Text = edzes.kaloria.ToString();

                HBCB_sportolo.SelectedValue = edzes.sportolo_id;
            }
        }

        // SPORTOLÓ RÖGZÍTÉSE
        private void HBBT_sportoloRogzit_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(HBTB_nev.Text) ||
                    string.IsNullOrWhiteSpace(HBTB_email.Text) ||
                    HBDP_szulDatum.SelectedDate == null)
                {
                    MessageBox.Show("Nem adtál meg minden adatot!");
                    return;
                }

                if (!HBEllenorzes.HBEmailellenorzes(HBTB_email.Text))
                {
                    MessageBox.Show("Hibás e-mail-cím!");
                    return;
                }

                if (HBDP_szulDatum.SelectedDate > DateTime.Today)
                {
                    MessageBox.Show("A születési dátum nem lehet jövőbeli!");
                    return;
                }

                if (HBSportolista.Any(x =>
                    x.email.ToLower() == HBTB_email.Text.Trim().ToLower()))
                {
                    MessageBox.Show("Ez az e-mail-cím már létezik!");
                    return;
                }

                HBSportolo ujSportolo = new HBSportolo()
                {
                    nev = HBTB_nev.Text.Trim(),
                    email = HBTB_email.Text.Trim(),
                    szuletesi_datum =
                        HBDP_szulDatum.SelectedDate.Value.ToString("yyyy-MM-dd")
                };

                Backend.POST(HBurl + "/uj_sportolo")
                    .Send(ujSportolo);

                MessageBox.Show("Sikeres rögzítés!");

                HBSportoloMezokUritese();
                HBAdatokBetoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }

        // SPORTOLÓ MÓDOSÍTÁSA
        private void HBBT_sportoloModositas_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                HBSportolo sportolo =
                    HBDG_sportoloTablazat.SelectedItem as HBSportolo;

                if (sportolo == null)
                {
                    MessageBox.Show("Nem választottál ki sort!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(HBTB_nev.Text) ||
                    string.IsNullOrWhiteSpace(HBTB_email.Text) ||
                    HBDP_szulDatum.SelectedDate == null)
                {
                    MessageBox.Show("Nem adtál meg minden adatot!");
                    return;
                }

                if (!HBEllenorzes.HBEmailellenorzes(HBTB_email.Text))
                {
                    MessageBox.Show("Hibás e-mail-cím!");
                    return;
                }

                if (HBDP_szulDatum.SelectedDate > DateTime.Today)
                {
                    MessageBox.Show("A születési dátum nem lehet jövőbeli!");
                    return;
                }

                if (HBSportolista.Any(x =>
                    x.email.ToLower() == HBTB_email.Text.Trim().ToLower()
                    && x.sportolo_id != sportolo.sportolo_id))
                {
                    MessageBox.Show("Ez az e-mail-cím már használatban van!");
                    return;
                }

                HBSportolo modositott = new HBSportolo()
                {
                    sportolo_id = sportolo.sportolo_id,
                    nev = HBTB_nev.Text.Trim(),
                    email = HBTB_email.Text.Trim(),
                    szuletesi_datum =
                        HBDP_szulDatum.SelectedDate.Value.ToString("yyyy-MM-dd")
                };

                Backend.PUT(HBurl + "/sportolo_modositas/" +
                    sportolo.sportolo_id)
                    .Send(modositott);

                MessageBox.Show("Sikeres módosítás!");

                HBSportoloMezokUritese();
                HBAdatokBetoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }

        // SPORTOLÓ TÖRLÉSE
        private void HBBT_sportoloTorles_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                HBSportolo sportolo =
                    HBDG_sportoloTablazat.SelectedItem as HBSportolo;

                if (sportolo == null)
                {
                    MessageBox.Show("Nem választottál ki sort!");
                    return;
                }

                if (HBEdzeseklista.Any(x =>
                    x.sportolo_id == sportolo.sportolo_id))
                {
                    MessageBox.Show(
                        "A sportolóhoz edzések tartoznak, ezért nem törölhető!");
                    return;
                }

                Backend.DELETE(HBurl + "/sportolo_torles/" +
                    sportolo.sportolo_id).Send();

                MessageBox.Show("Sikeres törlés!");

                HBSportoloMezokUritese();
                HBAdatokBetoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }

        // SPORTOLÓ MEZŐK ÜRÍTÉSE
        private void HBSportoloMezokUritese()
        {
            HBTB_nev.Clear();
            HBTB_email.Clear();
            HBDP_szulDatum.SelectedDate = null;
            HBDG_sportoloTablazat.SelectedItem = null;
        }

        // EDZÉS RÖGZÍTÉSE
        private void HBBT_edzesRogzit_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                if (HBDP_edzesdatum.SelectedDate == null ||
                    string.IsNullOrWhiteSpace(HBTB_idotartam.Text) ||
                    string.IsNullOrWhiteSpace(HBTB_kaloria.Text) ||
                    HBCB_sportolo.SelectedItem == null)
                {
                    MessageBox.Show("Nem adtál meg minden adatot!");
                    return;
                }

                if (!int.TryParse(HBTB_idotartam.Text, out int idotartam)
                    || idotartam <= 0)
                {
                    MessageBox.Show("Az időtartam nem megfelelő!");
                    return;
                }

                if (!int.TryParse(HBTB_kaloria.Text, out int kaloria)
                    || kaloria <= 0)
                {
                    MessageBox.Show("A kalória nem megfelelő!");
                    return;
                }

                HBSportolo sportolo =
                    HBCB_sportolo.SelectedItem as HBSportolo;

                HBEdzes ujEdzes = new HBEdzes()
                {
                    edzes_datum =
                        HBDP_edzesdatum.SelectedDate.Value.ToString("yyyy-MM-dd"),
                    idotartam = idotartam,
                    kaloria = kaloria,
                    sportolo_id = sportolo.sportolo_id
                };

                Backend.POST(HBurl + "/uj_edzes")
                    .Send(ujEdzes);

                MessageBox.Show("Sikeres edzésrögzítés!");

                HBEdzesMezokUritese();
                HBAdatokBetoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }

        // EDZÉS MÓDOSÍTÁSA
        private void HBBT_edzesModositas_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                HBEdzes edzes =
                    HBDG_edzesTablazat.SelectedItem as HBEdzes;

                if (edzes == null)
                {
                    MessageBox.Show("Nem választottál ki edzést!");
                    return;
                }

                if (HBDP_edzesdatum.SelectedDate == null ||
                    string.IsNullOrWhiteSpace(HBTB_idotartam.Text) ||
                    string.IsNullOrWhiteSpace(HBTB_kaloria.Text) ||
                    HBCB_sportolo.SelectedItem == null)
                {
                    MessageBox.Show("Nem adtál meg minden adatot!");
                    return;
                }

                if (!int.TryParse(HBTB_idotartam.Text, out int idotartam)
                    || idotartam <= 0)
                {
                    MessageBox.Show("Az időtartam nem megfelelő!");
                    return;
                }

                if (!int.TryParse(HBTB_kaloria.Text, out int kaloria)
                    || kaloria <= 0)
                {
                    MessageBox.Show("A kalória nem megfelelő!");
                    return;
                }

                HBSportolo sportolo =
                    HBCB_sportolo.SelectedItem as HBSportolo;

                HBEdzes modositott = new HBEdzes()
                {
                    edzes_id = edzes.edzes_id,
                    edzes_datum =
                        HBDP_edzesdatum.SelectedDate.Value.ToString("yyyy-MM-dd"),
                    idotartam = idotartam,
                    kaloria = kaloria,
                    sportolo_id = sportolo.sportolo_id
                };

                Backend.PUT(HBurl + "/edzes_modositas/" +
                    edzes.edzes_id)
                    .Send(modositott);

                MessageBox.Show("Sikeres módosítás!");

                HBEdzesMezokUritese();
                HBAdatokBetoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }

        // EDZÉS TÖRLÉSE
        private void HBBT_edzesTorles_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                HBEdzes edzes =
                    HBDG_edzesTablazat.SelectedItem as HBEdzes;

                if (edzes == null)
                {
                    MessageBox.Show("Nem választottál ki edzést!");
                    return;
                }

                Backend.DELETE(HBurl + "/edzes_torles/" +
                    edzes.edzes_id).Send();

                MessageBox.Show("Sikeres törlés!");

                HBEdzesMezokUritese();
                HBAdatokBetoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }

        // EDZÉS MEZŐK ÜRÍTÉSE
        private void HBEdzesMezokUritese()
        {
            HBDP_edzesdatum.SelectedDate = null;
            HBTB_idotartam.Clear();
            HBTB_kaloria.Clear();
            HBCB_sportolo.SelectedItem = null;
            HBDG_edzesTablazat.SelectedItem = null;
        }
    }
}
