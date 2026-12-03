using System.ComponentModel;

namespace DncfApi.Enums
{
    public enum ActionEffectuee
    {
        [Description("Enregistrement")]
        Enregistrement = 1, 

        [Description("Scanner")]
        Scanner = 2,

        [Description("Traiter")]
        Traiter = 3,

        [Description("Archiver")]
        Archiver = 4,

    }
}
