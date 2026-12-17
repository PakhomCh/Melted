using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Localization;

namespace Melted.MeltedCode.Utils
{
    public static class MeltedSelection
    {
        public static LocString ToInvoke => new("card_selection", $"{MainFile.ModPrefix}-TO_INVOKE");
    }
}