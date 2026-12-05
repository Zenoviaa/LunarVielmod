using ReLogic.Content;
using Stellamod.Common.DialogueTowning;
using Stellamod.Common.GooberDialogue;
using Stellamod.Common;
using Stellamod.Common.DialogueSystem;

namespace Stellamod.Content.Dialogue
{
    public class RysaGotAnythingDialogue : BaseDialogue
    {
        public override void GetTalkingParameters(ref SpeechBoxTalkingParameters parameters, int lineNumber)
        {
            parameters.profile = GooberDialoguePresets.Rysa;
        }


        public override int GetLength()
        {
            return 4;
        }
    }

    public class RysaLivingDialogue : BaseDialogue
    {
        public override void GetTalkingParameters(ref SpeechBoxTalkingParameters parameters, int lineNumber)
        {
            parameters.profile = GooberDialoguePresets.Rysa;
        }

        public override int GetLength()
        {
            return 4;
        }
    }
}
