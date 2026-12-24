using System.Collections.Generic;

namespace CV_app.Core
{
    public static class AppParameterDefaults
    {
        public static Dictionary<string, string> CreateDictionary()
        {
            return new Dictionary<string, string>
            {
                { "cameraid", "CCD1" },
                { "engserver", "false" },
                { "detpath", "" },
                { "recpath", "" },
                { "detpath_server", "" },
                { "recpath_server", "" },
                { "clspath", "" },
                { "keyspath", "" },
                { "detproto", "" },
                { "detmodel", "" },
                { "suprsproto", "" },
                { "suprsmodel", "" },
                { "output", "true" },
                { "imageprocess", "false" },
                { "imagespath", "Images" },
                { "imagesave", "ng" },
                { "mindiskfree", "1000" },
                { "capturedelay", "0" },
                { "readqr", "false" },
                { "qrcontent", "" },
                { "outgap", "0" },
                { "xstart", "0" },
                { "ystart", "0" },
                { "swidth", "0" },
                { "sheight", "0" },
                { "xoffset", "0" },
                { "yoffset", "0" },
                { "woffset", "0" },
                { "hoffset", "0" },
                { "matchthreshold", "0.8" },
                { "lasercontent", "" },
                { "mark_data", "06$-10.00$-10.00$20.00$20.00$" },
                { "laserox", "100" },
                { "laseroy", "100" },
                { "laseroa", "100" },
                { "laserob", "100" },
                { "lasercx", "0" },
                { "lasercy", "10" },
                { "laserca", "0" },
                { "lasercb", "0" },
                { "visionox", "0" },
                { "visionoy", "0" },
                { "visionor", "0" },
                { "scale", "0" },
                { "binary", "true" },
                { "binaryinverse", "false" },
                { "blocksize", "0" },
                { "filtersize", "0" },
                { "erodex", "0" },
                { "erodey", "0" },
                { "dilatex", "0" },
                { "dilatey", "0" },
                { "rangex", "0" },
                { "rangey", "0" }
            };
        }
    }
}
