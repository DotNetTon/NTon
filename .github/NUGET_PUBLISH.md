# NuGet publishing notes

- Every push to `master` runs the test job and checks the package versions in the ordered project list in `.github/workflows/publish-nuget.yml`.
- For each package, the workflow checks whether that exact ID/version already exists on nuget.org. Existing versions are skipped; missing versions are packed and pushed immediately before checking the next project.
- The project list is topologically ordered so dependencies are published before packages that depend on them. If a dependency's version changes, bump dependent package versions too so their newly packed metadata points at the published dependency version.
- The workflow uses nuget.org Trusted Publishing. Configure the policy for GitHub owner `DotNetTon`, repository `NTon`, workflow file `publish-nuget.yml`, and all package IDs in the workflow. Configure the repository Actions variable `NUGET_USER` with the nuget.org profile username associated with the policy.
- Tests and benchmarks are not published. Publishing currently proceeds after test failures; inspect the test result before relying on a release.
- Confirm each package ID is available to the NuGet account before its first publication.
