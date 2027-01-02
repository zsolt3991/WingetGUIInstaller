using Microsoft.Windows.Storage;
#if UNPACKAGED
using WingetGUIInstaller.Constants;
#endif

namespace WingetGUIInstaller.Services;

internal interface IApplicationDataProvider
{
    ApplicationData GetApplicationData();
}

internal sealed class ApplicationDataProvider : IApplicationDataProvider
{
    public ApplicationData GetApplicationData()
    {
#if UNPACKAGED
        return ApplicationData.GetForUnpackaged(
            UnpackagedApplicationDataConstants.Publisher,
            UnpackagedApplicationDataConstants.Product);
#else
        return ApplicationData.GetDefault();
#endif
    }
}
