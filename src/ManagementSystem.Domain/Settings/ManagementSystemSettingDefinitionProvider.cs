using Volo.Abp.Settings;

namespace ManagementSystem.Settings;

public class ManagementSystemSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(ManagementSystemSettings.MySetting1));
    }
}
