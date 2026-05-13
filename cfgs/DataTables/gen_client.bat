set GEN_CLIENT=../Luban/Luban.dll
set CONF_ROOT=.

dotnet %GEN_CLIENT% ^
    -t client ^
    -c cs-bin ^
    -d bin ^
    --conf %CONF_ROOT%\luban.conf ^
    -x outputCodeDir=../../LearnToUnity/Assets/Scripts/cfgs ^
    -x outputDataDir=../../LearnToUnity/Assets/cfgs