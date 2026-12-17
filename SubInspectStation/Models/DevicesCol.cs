using CameraFactory;
using CameraWorkOperator;
using MotionCard;
using OPTC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubInspectStation.Models
{
    public class DevicesCol
    {
        public DevicesCol() { }
        public DevicesCol(CameraBase main,CameraBase sub,MotionCardDevice card,OPTController controller)
        {
            MainCamera = main;
            SubCamera = sub;
            mCard = card;
            lightConfig = controller;
            _MainCameraOperator = new CameraWorkOperator.CameraWorkOperator(main, lightConfig);
            _SubCameraOperator = new CameraWorkOperator.CameraWorkOperator(sub, lightConfig);
        }

        public DevicesCol(CameraBase main, CameraBase sub, MotionCardDevice card, OPTController controller, CameraWorkOperator.CameraWorkOperator mainCameraWorkOperator, CameraWorkOperator.CameraWorkOperator subCameraWorkOperator)
        {
            MainCamera = main;
            SubCamera = sub;
            mCard = card;
            lightConfig = controller;
            _MainCameraOperator = mainCameraWorkOperator;
            _SubCameraOperator = subCameraWorkOperator;
        }
      
        public CameraBase MainCamera;

        public CameraBase SubCamera;

        /// <summary>
        /// opt主检光控
        /// </summary>
        public OPTController lightConfig = new OPTController();

        public MotionCardDevice mCard;

        public CameraWorkOperator.CameraWorkOperator _MainCameraOperator;

        public CameraWorkOperator.CameraWorkOperator _SubCameraOperator;


        public LenAdapterSystem.Adapters.BaseAdapter _LenAdapter;
        
    }
}
