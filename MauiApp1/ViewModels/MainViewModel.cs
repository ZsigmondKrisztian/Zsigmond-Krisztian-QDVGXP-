
using Mobile_Motion_Tracker.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Mobile_Motion_Tracker.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        //Accelerometer
        private string viewGforceData;
        private bool viewAccToggle;
        private string viewX;
        private string viewY;
        private string viewZ;
        private string viewA;
        private string viewAccIsOn;
        //Location
        
        private string viewLatitude;
        private string viewLongitude;
        private string viewGetLocOk;
        //Compass
        private double viewCompassData;
        private string viewCardinalDirection;
        private bool viewCompassToggle;
        private string viewCompIsOn;
        //Accelerometer prop
        public string ViewX
        {
            get { return viewX; }
            set { viewX = value; OnPropertyChanged(); }
        }
        public string ViewY
        {
            get { return viewY; }
            set { viewY = value; OnPropertyChanged(); }
        }
        public string ViewZ
        {
            get { return viewZ; }
            set { viewZ = value; OnPropertyChanged(); }
        }
        public string ViewA
        {
            get { return viewA; }
            set { viewA = value; OnPropertyChanged(); }
        }
        public string ViewGforceData
        {
            get { return viewGforceData; }
            set { viewGforceData = value; OnPropertyChanged(); }
        }
        public bool ViewAccToggle
        {
            get { return viewAccToggle; }
            set { viewAccToggle = value; OnPropertyChanged(); }
        }
        public string ViewAccIsOn
        {
            get { return viewAccIsOn; }
            set { viewAccIsOn = value; OnPropertyChanged(); }
        }
        //Location prop
        public string ViewLatitude
        {
            get { return viewLatitude; }
            set { viewLatitude = value; OnPropertyChanged(); }
        }
        public string ViewLongitude
        {
            get { return viewLongitude; }
            set { viewLongitude = value; OnPropertyChanged(); }
        }
        public string ViewGetLocOk
        {
            get { return viewGetLocOk; }
            set { viewGetLocOk = value; OnPropertyChanged(); }
        }
        //Compass prop
        public double ViewCompassData
        {
            get { return viewCompassData; }
            set { viewCompassData = value; OnPropertyChanged(); }
        }
        public string ViewCardinalDirection
        {
            get { return viewCardinalDirection; }
            set { viewCardinalDirection = value; OnPropertyChanged(); }
        }
        public bool ViewCompassToggle
        {
            get { return viewCompassToggle; }
            set { viewCompassToggle = value; OnPropertyChanged(); }
        }
        public string ViewCompIsOn
        {
            get { return viewCompIsOn; }
            set { viewCompIsOn = value; OnPropertyChanged(); }

        }

        //Constructor
        public MotionData motionData = new MotionData();
        public MainViewModel()
        {

        }
        //Metods
        public void CallAcc()
        {
            motionData.GetAccelerometer(ViewAccToggle);
            Accelerometer.Default.ReadingChanged += TrigAcc;
        }
        public void TrigAcc(object? sender ,AccelerometerChangedEventArgs e)
        {
            ViewX = motionData.X;
            ViewY = motionData.Y;
            ViewZ = motionData.Z;
            ViewA = motionData.A;
            ViewGforceData = motionData.GforceData;
        }
        public async void CallGetLocation()
        {
            
            motionData.GetLocation();
            

            if (motionData.Location != null && motionData.LocError.Equals(""))
                {
                    ViewLatitude = $"{Math.Round(motionData.Location.Latitude, 4).ToString()}";
                    ViewLongitude = $"{Math.Round(motionData.Location.Longitude, 4).ToString()}";
                    ViewGetLocOk = "Helymeghatározás sikeres";
                }
                else if(motionData.LocError.Equals(""))
                {
                    ViewGetLocOk = "Helymeghatározás sikertelen";
                }
                else
                {
                    ViewGetLocOk = motionData.LocError;
                }
            
           
            
        }
        public void CallCompass()
        {
            motionData.GetCompass(ViewCompassToggle);
            Compass.Default.ReadingChanged += TrigCompass;
        }
        public void TrigCompass(object? csender,CompassChangedEventArgs ce)
        {
            ViewCompassData = motionData.CompassData;
            ViewCardinalDirection = motionData.CardinalDirection;
        }
        public void AccIsOn()
        {
            if (viewAccToggle)
            {
                ViewAccIsOn = "Mérés bekapcsolva";
            }
            else
            {
                ViewAccIsOn = "Mérés kikapcsolva";
            }
        }
        public void CompIsOn()
        {
            if (ViewCompassToggle)
            {
                ViewCompIsOn = "Mérés bekapcsolva";
            }
            else
            {
                ViewCompIsOn = "Mérés kikapcsolva";
            }
        }
    }
}
