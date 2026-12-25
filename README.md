# ClockLab · Часы и секундомер

Лабораторная работа № 2, индивидуальный вариант. Приложение на C# и .NET MAUI для Windows x64.

[Скачать для Windows x64](https://github.com/wheiww/ClockLab/releases/latest/download/ClockLab-win-x64.zip) · [Результаты сборок](https://github.com/wheiww/ClockLab/actions/workflows/windows.yml)

![Пример отрисовки часов и работающего секундомера](preview.png)

## Запуск

1. Скачайте архив **ClockLab-win-x64.zip** из последнего [релиза](https://github.com/wheiww/ClockLab/releases/latest).
2. Распакуйте весь архив в отдельную папку.
3. Запустите **ClockLab.exe** из этой папки. Все библиотеки должны остаться рядом с программой.

Приложение рассчитано на Windows 10 версии 2004 и новее, включая Windows 11, на компьютерах x64. В сборку включены .NET и Windows App SDK.

## Управление

Слева видны местное время на циферблате и цифровые часы в формате ЧЧ:ММ:СС. Справа секундомер показывает часы, минуты, секунды и сотые доли секунды.

| Кнопка | Действие |
| --- | --- |
| Старт | Начинает отсчёт с нуля |
| Пауза | Фиксирует результат |
| Продолжить | Возобновляет отсчёт без учёта времени на паузе |
| Сброс | Останавливает отсчёт и обнуляет результат в любом состоянии |

## Устройство программы

- [MainPage](ClockLab/MainPage.cs) размещает два независимых компонента рядом в одной строке.
- [ClockView](ClockLab/Components/ClockView.cs) считывает местное время через `DateTime.Now` и планирует обновление на границе следующей секунды. Циферблат и цифровая строка получают одно значение времени.
- [StopwatchView](ClockLab/Components/StopwatchView.cs) обрабатывает нажатия кнопок. [StopwatchModel](ClockLab/Core/StopwatchModel.cs) складывает продолжительность завершённых интервалов с текущим интервалом. Для измерения используется монотонный счётчик `TimeProvider.GetTimestamp()`.
- [Faces](ClockLab/Drawing/Faces.cs) вычисляет положение стрелок. За секунду секундная стрелка поворачивается на 6°, за минуту минутная тоже проходит 6°, за час часовая проходит 30°. При расчёте положения часовой стрелки учитываются минуты и секунды.
- [Segments](ClockLab/Drawing/Segments.cs) строит цифры из семи отрезков. [Lettering](ClockLab/Drawing/Lettering.cs) рисует буквы ломаными. [DrawingSurface](ClockLab/Components/DrawingSurface.cs) переводит координаты в размер окна и выводит линии, круги и окружности через `GraphicsView` и `ICanvas`. Кнопки принимают нажатия, их подписи также нарисованы отрезками.

## Проверка и сборка из исходников

Из корня репозитория запустите проверки с .NET SDK 10. Для них достаточно консольного проекта, установка MAUI не требуется.

```sh
dotnet run --project Checks/Checks.csproj -c Release
```

Проверки охватывают смену суток, углы стрелок, работу секундомера, переходы через минуту и час, отображение цифр и границы рисунков. В тестах можно продвинуть время вручную.

Для локальной сборки в Windows выполните в PowerShell с установленным .NET SDK 10 следующие команды.

```powershell
dotnet workload install maui-windows
dotnet publish ClockLab/ClockLab.csproj -f net10.0-windows10.0.19041.0 -c Release -p:RuntimeIdentifierOverride=win-x64 -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true -p:SelfContained=true -o artifacts/app
.\artifacts\app\ClockLab.exe
```

[GitHub Actions](.github/workflows/windows.yml) выполняет проверки и собирает приложение только на Windows. Перед упаковкой задача запускает ClockLab.exe, ждёт появления главного окна и проверяет, что оно отвечает. Успешная сборка основной ветки публикует ZIP в разделе Releases. В разделе Actions также сохраняется артефакт с файлами приложения.
