using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Topshelf;

using Authenticatr.Core.Util;

namespace Authenticatr.Service {
    static class Program {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static int Main() {
            return (int)HostFactory.Run(x => {
                x.Service<AuthenticatrService>(s => {
                    s.ConstructUsing(name => new AuthenticatrService());
                    s.WhenStarted((service, hostControl) => service.Start(hostControl));
                    s.WhenStopped((service, hostControl) => service.Stop(hostControl));

                    s.WhenCustomCommandReceived((service, hostControl, command) => {
                        switch (command) {
                            case (int)ServiceHelper.AuthenticatorServiceCommands.RefreshSettingsNoReload:
                                service.ReloadSettings(false);
                                break;
                            case (int)ServiceHelper.AuthenticatorServiceCommands.RefreshSettingsReloadService:
                                service.ReloadSettings(true);
                                break;
                            case (int)ServiceHelper.AuthenticatorServiceCommands.ReloadServiceNoSettingsRefresh:
                                service.ReloadService();
                                break;
                        }
                    });
                });

                x.RunAsLocalSystem();
                x.StartAutomatically();

                x.EnableServiceRecovery(rc => {
                    rc.RestartService(0); // Restart service immediately on first failure
                    rc.RestartService(0); // Restart service immediately on second failure
                    rc.RestartService(0); // Restart service immediately on subsequent failures
                    rc.OnCrashOnly();
                    rc.SetResetPeriod(1); // Reset fail count after 1 day (matches 1 hour minimum granularity Windows allows)
                });

                x.SetServiceName("Authenticatr.Service");
                x.SetDisplayName("Authenticatr Windows OTP Service");
                x.SetDescription("Provides OATH authentication services for Authenticatr");
            });
        }
    }
}
