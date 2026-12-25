$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$revision = 'ff5611ce451ed7c06ab10199a9df70ded29c3ecf'
if (!(Test-Path 'mapping/.git')) {
 git clone https://github.com/marcosvilhena87/FM2008.mapping.git mapping
 if ($LASTEXITCODE -ne 0) { throw 'Clone failed' }
}
git -C mapping checkout --detach $revision
if ($LASTEXITCODE -ne 0) { throw 'Checkout failed' }
