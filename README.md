# Open With SourceGit

A Visual Studio Extension that opens the associated git repo of a project or solution with SourceGit. A clone of a similar tool for SourceGit, by Steven Roeland (rwlnd)


[![Build Status](https://dev.azure.com/codestackbv/OpenWithSourceGit/_apis/build/status/rwlnd.OpenWithSourceGit?branchName=master)](https://dev.azure.com/codestackbv/OpenWithSourceGit/_build/latest?definitionId=1&branchName=master)

Download the latest version from the [Visual Studio Marketplace](https://marketplace.visualstudio.com/items?itemName=MartinSmith1968.OpenWithSourceGit)

## How it looks

The extension adds an `Open With SourceGit` entry to the right-click context menu of a project and solution item in the Solution Explorer.

![Open With SourceGit Context Menu Entry](images/context-menu-entry.png)

## How it works

The extension will check if the selected solution explorer item has an associated git repository by looking for the `.git` folder. If a `.git` folder is found, the repository will be opened with SourceGit.

When you selected a project item that does not have an associated git repository, an extra check for a git repository is made on solution level. If a `.git` folder is found at solution level, this one will be opened with SourceGit.

## Prerequisite

At the risk of stating the obvious, you need to have SourceGit installed at its default installation location.

## Supported versions

- Visual Studio 2017
- Visual Studio 2019
- Visual Studio 2022

## Why

This extension came to life because I am an avid SourceGit user and always missed the integration with Visual Studio. At some point I was tired of doing the same manual process ( isn't this how ALL good developer ideas come to life? ) to open my repository in SourceGit so I decided to automate things a bit. Instead of just building something for myself I decided to put some more effort in it and make it an official marketplace extension. This way I hope that it will be of use to a few more people than just me.

## Building

This is a Visual Studio VSIX extension project that requires MSBuild with Visual Studio SDK support. 

**Use the provided build script:**
```powershell
.\build.ps1 -Configuration Debug   # or Release
```

**Note:** `dotnet build` will not work with this project type as it requires the Visual Studio SDK targets that are only available through Visual Studio's MSBuild. The build script automatically uses the correct MSBuild instance.

## Contributing

Please, feel free to contribute. I would suggest creating a new issue if you encounter any bug or weird glitch. Also, when you think of a nice improvement/feature, start the discussion in the issues section or fire up a PR.

## Shoutouts

This extension is a clone of the awesome work by Steven Roeland for [Open With SourceGit](https://github.com/rwlnd/OpenWithSourceGit). All shoutouts and praise there is as relevant here.

## License

[MIT](LICENCE)
