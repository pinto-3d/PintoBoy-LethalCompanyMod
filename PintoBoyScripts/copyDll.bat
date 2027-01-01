
FOR /F %%i IN (copyDllSettings) DO set PintoBoyAssetBundlePath=%%i
echo copying from %1 to %PintoBoyAssetBundlePath%
copy %1 %PintoBoyAssetBundlePath%
echo copied %1 to %PintoBoyAssetBundlePath%