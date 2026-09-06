using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enums
{

    public enum AssetStatus
    {
        Available,
        CheckedOut,
        Reserved,
        InTransit,
        UnderMaintenance,
        Lost,
        Stolen,
        Damaged,
        Discarded,
        OnDisplay,
        InRepair,
        OnHold,
        Archived
    }

    public enum Condition
    {
        New,
        LikeNew,
        VeryGood,
        Good,
        Fair,
        Poor,
        Damaged,
        Unusable
    }
}