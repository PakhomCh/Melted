using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Melted.MeltedCode.Utils
{
    public sealed class AttunementCurrentVar : DynamicVar
    {
        public const string DefaultName = "AttunementCurrent";

        public AttunementCurrentVar(decimal amount) : base(DefaultName, amount)
        {
        }

        public AttunementCurrentVar(string name, decimal amount) : base(name, amount)
        {
        }
    }

    public sealed class AttunementRequiredVar : DynamicVar
    {
        public const string DefaultName = "AttunementRequired";

        public AttunementRequiredVar(decimal amount) : base(DefaultName, amount)
        {
            this.WithTooltip();
        }

        public AttunementRequiredVar(string name, decimal amount) : base(name, amount)
        {
            this.WithTooltip();
        }
    }

    public static class AttunementDynamicVarSetExtensions
    {
        public static DynamicVar AttunementCurrent(this DynamicVarSet dynamicVars)
        {
            return dynamicVars[AttunementCurrentVar.DefaultName];
        }

        public static DynamicVar AttunementRequired(this DynamicVarSet dynamicVars)
        {
            return dynamicVars[AttunementRequiredVar.DefaultName];
        }
    }
}

