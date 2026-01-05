using NeptuneEvo.EternalDev.VehicleLivery.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NeptuneEvo.EternalDev.VehicleLivery.Extensions
{
    public static class Stickers
    {
        public static List<object> ConvertToDTO(this List<StickerPosition> stickerPositions)
        {
            return stickerPositions.Select(x => {
                var stickerData = Manager.Config.Stickers.FirstOrDefault(f => f.Id == x.Id);
                return new { x.Id, x.ScaleX, x.ScaleY, x.FlipH, x.FlipV, x.Rotate, x.X, x.Y, Path = stickerData is null ? "" : stickerData.Path };
            }).ToList<object>();
        }
    }
}
