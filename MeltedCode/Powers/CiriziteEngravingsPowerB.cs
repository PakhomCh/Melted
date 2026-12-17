using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Melted.MeltedCode.Cards;

namespace Melted.MeltedCode.Powers
{
    public class CiriziteEngravingsPowerB : TemporaryDexterityPower
    {
        public override AbstractModel OriginModel => ModelDb.Card<CiriziteEngravingsMelted>();
    }
}
