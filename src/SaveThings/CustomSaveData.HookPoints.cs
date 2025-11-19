namespace Bowmaster.SaveThings;

public partial class CustomSaveData
{
    public static void RainWorldGameOnWin(On.RainWorldGame.orig_Win orig, RainWorldGame self, bool malnourished, bool fromWarpPoint)
    {
        if (self.manager.upcomingProcess != null)
        {
            orig(self, malnourished, fromWarpPoint);
            return;
        }

        var flag = false;
        if (!self.rainWorld.ExpeditionMode && self.StoryCharacter == Const.BowName)
        {
            flag = true;
        }
        orig(self, malnourished, fromWarpPoint); //Save after orig so malnourished is fetched properly
        if (flag)
        {
            //save story specific here
        }
    }

    public static void StoryGameSessionOnctor(On.StoryGameSession.orig_ctor orig, StoryGameSession self, SlugcatStats.Name savestatenumber, RainWorldGame game)
    {
        orig(self, savestatenumber, game);

        if (!game.rainWorld.ExpeditionMode && savestatenumber == Const.BowName)
        {
            //load story specific here
        }
    }
}