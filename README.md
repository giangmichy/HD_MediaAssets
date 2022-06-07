# HD.Station.MediaAssets

HD Core class library

## Master branch status

| Build Stage         | Windows | Linux | MacOS |
|---------------------|---------|-------|-------|
| CLI Build           | [![Build Status](https://devops.hdstation.net/HDUltrasoft/HDStation/_apis/build/status/HD.Station.MediaAssets%20CI?repoName=HD.Station.MediaAssets&branchName=master&stageName=Build%20and%20Unit%20Test&jobName=CLI%20build&configuration=CLI%20build%20Windows)](https://devops.hdstation.net/HDUltrasoft/HDStation/_build/latest?definitionId=48&repoName=HD.Station.MediaAssets&branchName=master) | [![Build Status](https://devops.hdstation.net/HDUltrasoft/HDStation/_apis/build/status/HD.Station.MediaAssets%20CI?repoName=HD.Station.MediaAssets&branchName=master&stageName=Build%20and%20Unit%20Test&jobName=CLI%20build&configuration=CLI%20build%20Linux)](https://devops.hdstation.net/HDUltrasoft/HDStation/_build/latest?definitionId=48&repoName=HD.Station.MediaAssets&branchName=master) |
| CLI Preview Build   | [![Build Status](https://devops.hdstation.net/HDUltrasoft/HDStation/_apis/build/status/HD.Station.MediaAssets%20CI?repoName=HD.Station.MediaAssets&branchName=master&stageName=Build%20and%20Unit%20Test&jobName=CLI%20preview%20build&configuration=CLI%20preview%20build%20Windows)](https://devops.hdstation.net/HDUltrasoft/HDStation/_build/latest?definitionId=48&repoName=HD.Station.MediaAssets&branchName=master) | [![Build Status](https://devops.hdstation.net/HDUltrasoft/HDStation/_apis/build/status/HD.Station.MediaAssets%20CI?repoName=HD.Station.MediaAssets&branchName=master&stageName=Build%20and%20Unit%20Test&jobName=CLI%20preview%20build&configuration=CLI%20preview%20build%20Linux)](https://devops.hdstation.net/HDUltrasoft/HDStation/_build/latest?definitionId=48&repoName=HD.Station.MediaAssets&branchName=master) |
| Visual Studio Build | [![Build Status](https://devops.hdstation.net/HDUltrasoft/HDStation/_apis/build/status/HD.Station.MediaAssets%20CI?repoName=HD.Station.MediaAssets&branchName=master&stageName=Build%20and%20Unit%20Test&jobName=Visual%20Studio%20build.)](https://devops.hdstation.net/HDUltrasoft/HDStation/_build/latest?definitionId=48&repoName=HD.Station.MediaAssets&branchName=master) | |


| Packages Stage      | Linux |
|---------------------|-------|
| HD Ultrasoft        | [![Build Status](https://devops.hdstation.net/HDUltrasoft/HDStation/_apis/build/status/HD.Station.MediaAssets%20CI?repoName=HD.Station.MediaAssets&branchName=master&stageName=hdultrasoft%20packages)](https://devops.hdstation.net/HDUltrasoft/HDStation/_build/latest?definitionId=48&repoName=HD.Station.MediaAssets&branchName=master) |
| HD Vietnam          | [![Build Status](https://devops.hdstation.net/HDUltrasoft/HDStation/_apis/build/status/HD.Station.MediaAssets%20CI?repoName=HD.Station.MediaAssets&branchName=master&stageName=hdvietnam%20packages)](https://devops.hdstation.net/HDUltrasoft/HDStation/_build/latest?definitionId=48&repoName=HD.Station.MediaAssets&branchName=master) |
| Broadcast Ultrasoft | [![Build Status](https://devops.hdstation.net/HDUltrasoft/HDStation/_apis/build/status/HD.Station.MediaAssets%20CI?repoName=HD.Station.MediaAssets&branchName=master&stageName=broadcast%20packages)](https://devops.hdstation.net/HDUltrasoft/HDStation/_build/latest?definitionId=48&repoName=HD.Station.MediaAssets&branchName=master) |

## Custom Local Build

Read [Customize your build](https://docs.microsoft.com/en-us/visualstudio/msbuild/customize-your-build)
to known more about custom build options.

### Common Properties
You can change common properties for all project by setting properties in
`Directory.Build.props` files.

Below is listed of custom properties we are using in build process:

#### Company and Product Information
| Name              | Default Value     | Description |
|-------------------|-------------------|-------------|
| BUILD_COMPANY     | HD Ultrasoft LLC. | Who company owned product. |
| BUILD_PRODUCT     | HD Station        | What is product name. |
| BUILD_DESCRIPTION | `$(BUILD_PRODUCT)` - Contents Managment System by `$(BUILD_COMPANY)` | The assembly description. |
| BUILD_COMPANY_TAG | HDUltrasoft | The short name of company, it's will used to include company specific resource like package icon. It should not contains space.  |

#### Framework and Versioning
| Name                      | Default Value | Description |
|---------------------------|---------------|-------------|
| BUILD_VERSION             | `4.6.0`       | The main version of package. |
| BUILD_TAG                 | HDUltrasoft   | The prerelease version tag.  |
| STATION_REF_VERSION       | `4.6.0-HDUltrasoft.*` | The version to reference other HD packages, normally it will be calculated from `BUILD_VERSION` and `BUILD_TAG`.|
| LIBRARY_TARGET_FRAMEWORKS | `netstandard2.0`;`netstandard2.1` | The target frameworks when we build `netstandard` target library.|
| APP_TARGET_FRAMEWORKS     | `net6.0` | The target frameworks when we build dotnet app or library. |
| NET_MINIMUM_VERSION       | `2.1.*` | The minimum version for `.net` framework packages. |
| NET_APP_2_2_VERSION       | `2.2.*` | The version used when we need specified `netcoreapp2.2` packages. |
| NET_APP_3_1_VERSION       | `3.1.*` | The version used when we need specified `netcoreapp3.1` packages. |
| NET_APP_5_0_VERSION       | `5.0.*` | The version used when we need specified `net5.0` packages. |
| NET_APP_6_0_VERSION       | `6.0.*` | The version used when we need specified `net6.0` packages. |
| NET_FX_VERSION            | `4.*`   | The version used when we reference base `.net` packages. |
| NET_TEST_SDK_VERSION      | `16.*`  | The unit test sdk version. |
| NET_MSTEST_VERSION        | `2.*`   | The version of `MSTest V2` Adapter. |
| NET_XUNIT_VERSION         | `2.*`   | The version of `xUnit` Adapter. |
| NET_COVERLET_VERSION      | `3.*`   | The version of `coverlet` code covarage collector. |
| NET_SDK_VERSION           | `6.0.x` | The `.net` framework toolset used to build project. This only have meaning on server build. |

### Common Build Output
If you want all build result output to common directory,
or you have a fast disk (like ramdisk or nvme).
You can set enviroment variable `RamdiskBuildPath`,
build process will using this directory for all build result
and intermediate output.

### `$(MSBuildProjectFullPath).user` file

Normaly, when you change `Directory.Build.props` or `Directory.Build.targets`,
the `git` will track the change you make. If you only want to make change localy,
you can create a `ProjectName.user` beside your project file, msbuild target will
import these file in build process.
