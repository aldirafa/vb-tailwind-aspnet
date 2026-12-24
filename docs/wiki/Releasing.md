Pushing a version tag tests the package, publishes it to nuget.org and creates a GitHub release.

## Once: trust the workflow

The workflow uses [Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing), so no API key is stored on GitHub.

1. Sign in to [nuget.org](https://www.nuget.org) and choose **Trusted Publishing** in the menu under your name.
2. Add a policy with these values:

   | Field | Value |
   | --- | --- |
   | Repository owner | `aldirafa` |
   | Repository | `vb-tailwind-aspnet` |
   | Workflow file | `release.yml` |
   | Environment | Leave empty |

3. If your nuget.org name is not `aldirafa`, add a repository variable `NUGET_USER` with your name, under **Settings > Secrets and variables > Actions > Variables**.

## Every release

```
git tag v0.1.0
git push origin v0.1.0
```

The version comes from the tag. A tag such as `v0.2.0-beta.1` makes a prerelease.

A version on nuget.org cannot be deleted or replaced, only hidden. If something is wrong, fix it and release the next version.
