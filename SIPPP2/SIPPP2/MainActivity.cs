using System;
using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;

namespace SIPPP2
{
    [Activity(Label = "SIPPP2", MainLauncher = true, Icon = "@drawable/zupla_app_icon", Theme = "@style/AppTheme")]
    public class MainActivity : Activity
    {
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Set our view from the "main" layout resource
            SetContentView(Resource.Layout.Main);

            // Get our button from the layout resource,
            // and attach an event to it
            ((Button)FindViewById(Resource.Id.btnOperadorDeLineaDePP2)).Click += btnOperadorDeLineaDePP2_Click;
            ((Button)FindViewById(Resource.Id.btnIngenieroDeOperacionesDePP2)).Click += btnIngenieroDeOperacionesDePP2_Click;
        }

        private void btnOperadorDeLineaDePP2_Click(object sender, EventArgs e)
        {
            Intent launchIntent = PackageManager.GetLaunchIntentForPackage("zulpa.SIPPP2OperadorDeLinea");
            if (launchIntent != null)
            {
                launchIntent.SetFlags(ActivityFlags.ReorderToFront);
                StartActivity(launchIntent);
            }
        }

        private void btnIngenieroDeOperacionesDePP2_Click(object sender, EventArgs e)
        {
            Intent launchIntent = PackageManager.GetLaunchIntentForPackage("zulpa.SIPPP2IngenieroDeOperaciones");
            if (launchIntent != null)
            {
                launchIntent.SetFlags(ActivityFlags.ReorderToFront);
                StartActivity(launchIntent);
            }
        }
    }
}

