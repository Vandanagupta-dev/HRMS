using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.SharedService
{
    public class ImagesDirectoryStructure
    {
        public static string getImagesPath(ImagesDirectoryNameEnum dirName)
        {
            switch (dirName)
            {
                case ImagesDirectoryNameEnum.UserImages:
                    return "User{0}/Personal/{1}";
                case ImagesDirectoryNameEnum.AadharCard:
                    return "User{0}/IdProof/AadharCard";
                case ImagesDirectoryNameEnum.Passport:
                    return "User{0}/IdProof/Passport";
                case ImagesDirectoryNameEnum.PanCard:
                    return "User{0}/IdProof/PanCard";
                case ImagesDirectoryNameEnum.VoterCard:
                    return "User{0}/IdProof/VoterCard";
                default:
                    return "Pics/";
            }
        }


        public static String IdProofImage(String imgName, int type,string FileType)
        {
            String Path = string.Empty;
            switch (type)
            {
                case 1:
                    Path = string.Format("Upload/{0}/{1}.{2}", ImagesDirectoryStructure.getImagesPath(ImagesDirectoryNameEnum.UserImages), imgName, FileType);
                    break;
                case 2:
                    Path = string.Format("Upload/{0}/{1}.{2}", ImagesDirectoryStructure.getImagesPath(ImagesDirectoryNameEnum.AadharCard), imgName, FileType);
                    break;
                case 3:
                    Path = string.Format("Upload/{0}/{1}.{2}", ImagesDirectoryStructure.getImagesPath(ImagesDirectoryNameEnum.VoterCard), imgName, FileType);
                    break;
                case 4:
                    Path = string.Format("Upload/{0}/{1}.{2}", ImagesDirectoryStructure.getImagesPath(ImagesDirectoryNameEnum.PanCard), imgName, FileType);
                    break;
                case 5:
                    Path = string.Format("Upload/{0}/{1}.{2}", ImagesDirectoryStructure.getImagesPath(ImagesDirectoryNameEnum.Passport), imgName, FileType);
                    break;
                default:
                    break;
            }
            return Path;

        }
    }
    public enum ImagesDirectoryNameEnum
    {
        UserImages = 1,
        AadharCard = 2,
        Passport = 3,
        PanCard = 4,
        VoterCard = 5,
        
    }
}
