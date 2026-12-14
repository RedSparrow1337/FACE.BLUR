# Faceblur для SPT 4.1.6

Клиентский плагин BepInEx добавляет мозаику на лица персонажей в рейде. Режим `Show only after death` показывает мозаику после смерти персонажа. Настройки доступны в **F12 → Faceblur**.

## Сборка DLL

Из папки с проектом запусти:

```powershell
dotnet build .\Faceblur.csproj -c Release -p:SPT=D:\SPT
```

Файл появится в `bin\Release\netstandard2.1\Faceblur.dll`. Для установки положи его в `D:\SPT\BepInEx\plugins\Faceblur` рядом с `faceblur.bundle`. Если Faceblur уже установлен, можно использовать имеющийся бандл.

## Сборка бандла шейдера

В Unity 2022.3.x с Built-in Render Pipeline помести `Faceblur.shader` в `Assets\Faceblur`, а `BuildBundle.cs` в `Assets\Editor`. Выбери **Faceblur → Build Bundle**. Готовый `faceblur.bundle` появится в `Assets\Out`.
