
using Mobile_Motion_Tracker.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mobile_Motion_Tracker.Models
{
    public class MotionData
    {
        //location
        private Location location;
        private string locError;
        public string LocError
        {
            get {  return locError; }
            set { locError = value; }
        }
        public Location Location
        {
            get { return location; }
            set { location = value; }
        }
        //accelerometer 

        private Vector3 accRawAdat;
        private bool toggled;
        private string? gforceData;
        private string x;
        private string y;
        private string z;
        private string a;
        public string? GforceData
        {
            get
            {
                return gforceData;
            }
            set
            {
                gforceData = value;
                
            }
        }

        public Vector3 AccRawData
        {
            get { return accRawAdat; }
            set
            {
                accRawAdat = value;
               
            }
        }
        public bool Toggled
        {
            get { return toggled; }
            set
            {
                toggled = value;
                
            }
        }
        public string X
        {
            get { return x; }
            set { x = value; }
        }
        public string Y
        {
            get { return y; }
            set { y = value; }
        }
        public string Z
        {
            get { return z; }
            set { z = value; }
        }
        public string A
        {
            get { return a; }
            set {  a = value; }
        }
        //Compass kimenő értékek
        private double compassData;
        private string? cardinalDirection;
        public double CompassData
        {
            get
            {
                return compassData;
            }
            set
            {
                compassData = value;
                
            }
        }
        public string? CardinalDirection
        {
            get
            {
                return cardinalDirection;
            }
            set
            {
                cardinalDirection = value;
               

            }
        }
        public MotionData()
        {
           
        }

        public void Accelerometer_ReadChange(object? sender, AccelerometerChangedEventArgs e)
        {

             AccRawData = e.Reading.Acceleration;
            
             X =$"{Math.Round(AccRawData.X, 2).ToString()} g" ;
             Y =$"{Math.Round(AccRawData.Y, 2).ToString()} g";
             Z = $"{Math.Round(AccRawData.Z, 2).ToString()} g";
             double acc = Math.Round(Math.Sqrt(Math.Pow(AccRawData.X, 2) + Math.Pow(AccRawData.Y, 2) + Math.Pow(AccRawData.Z, 2)), 2);
             double d = Math.Abs(acc - 1);
             if (d < 0.15)
             {
                GforceData = "Nyugalomban";
             }
             else if (d >= 0.15 && d <= 0.50)
             {
                GforceData = "Enyhe mozgás";
             }
             else
             {
                GforceData = "Erős mozgás";
             }
            A = $"{acc} g";
           
        }
        public void GetAccelerometer(bool accelerometerToggle)
        {
            if (accelerometerToggle)
            {
                Accelerometer.Default.Start(SensorSpeed.UI);
                Accelerometer.Default.ReadingChanged += Accelerometer_ReadChange;
                
            }
            else
            {
                Accelerometer.Default.Stop();
                Accelerometer.Default.ReadingChanged += Accelerometer_ReadChange;
            }
        }


        public async void GetLocation()
        {
            try
            {
                LocError = "";
                var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                if (status != PermissionStatus.Granted)
                {
                    return;
                }
                else
                {
                    GeolocationRequest request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                    CancellationTokenSource _cancelTokenSource = new CancellationTokenSource();

                    Location = await Geolocation.Default.GetLocationAsync(request, _cancelTokenSource.Token);
                }
            }
            catch(FeatureNotSupportedException)
            {
                LocError="A helymeghatározás nem elérhető az eszközön";
            }
            catch(FeatureNotEnabledException)
            {
                LocError = "A helymeghatározás nincs bekapcsolva";
            }
        }
        private void Compass_change(object? sender, CompassChangedEventArgs e)
        {
            double data = e.Reading.HeadingMagneticNorth;
            int degrees = Convert.ToInt32(Math.Round(data, 0));
            if (degrees == 360)
            {
                degrees = 0;
            }
            CompassData = degrees;
            if (data >= 337.5 && data < 360 || data >= 0 && data < 22.5)
            {
                CardinalDirection = "Észak";
            }
            else if (data >= 22.5 && data < 67.5)
            {
                CardinalDirection = "Északkelet";
            }
            else if (data >= 67.5 && data < 112.5)
            {
                CardinalDirection = "Kelet";
            }
            else if (data >= 112.5 && data < 157.5)
            {
                CardinalDirection = "Délkelet";
            }
            else if (data >= 157.5 && data < 202.5)
            {
                CardinalDirection = "Dél";
            }
            else if (data >= 202.5 && data < 247.5)
            {
                CardinalDirection = "Délnyugat";
            }
            else if (data >= 247.5 && data < 292.5)
            {
                CardinalDirection = "Nyugat";
            }
            else if (data >= 292.5 && data < 337.5)
            {
                CardinalDirection = "Északnyugat";
            }
            CardinalDirection = $"Égtáj: {CardinalDirection}";

        }

        public void GetCompass(bool compassToggle)
        {
            
            if (compassToggle == true)
            {
                  Compass.Default.Start(SensorSpeed.UI);
                  Compass.Default.ReadingChanged += Compass_change;
            }
            else
            { 
                 Compass.Default.Stop();
                 Compass.Default.ReadingChanged += Compass_change;
            }
            

        }

    }
}
