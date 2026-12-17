/****************************************************************************/
/*  Department  :   AOI Hans*Laser                                          */
/*  File Name   :   MotionCardFactory.cs                                    */
/*  Purpose     :   Motion card Module                                      */
/*  Date        :   2018/7/19                                               */
/*  Programmer  :   ZhouF	                                                */
/****************************************************************************/
using MotionCard.ADlinks;
using MotionCard.YMC;
using MotionCard.Leadshine;
using MotionCard.ADlink_E;
using System.Xml.Serialization;
using System.ComponentModel;
using MotionCard.Googol_E;

namespace MotionCard
{
    public class MotionCardManager    
    {

        [XmlIgnore]
        public IMotionCard _Card;

        public MotionCardConfig config=new MotionCardConfig();


        public bool InitMotionCard()
        {
            try
            {
                if (config == null) config = new MotionCardConfig();

                //IMotionCard _Card;
                if (config.Type == MCardType.固高)
                {
                    //_Card = new MotionCard_Googol(config);
                }
                else if (config.Type == MCardType.凌华)
                {
                    _Card = new MotionCard_ADLink(config);
                }
                else if (config.Type == MCardType.凌华总线)
                {
                    _Card = new MotionCard_ADLink_E(config);
                }
                else if (config.Type == MCardType.固高总线)
                {
                    _Card = new MotionCard_Googol_E(config);
                }

                return true;
            }
            catch (System.Exception)
            {

                return false;
            }

           
        }

    }
}
