# Symmetric

<img width="1548" height="1056" alt="Image" src="https://github.com/user-attachments/assets/d60bc87f-b269-43fe-933a-f9aee71c8fe7" />

WPF-приложение для интерактивного рисования симметричных узоров и калейдоскопических фигур.

![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![WPF](https://img.shields.io/badge/WPF-MVVM-blue)
![License](https://img.shields.io/badge/License-MIT-green)

## Описание

**Symmetric** позволяет создавать красивые симметричные рисунки в реальном времени. Пользователь рисует курсором на холсте, а приложение автоматически зеркалирует мазки по заданным осям симметрии, создавая калейдоскопический эффект.

## Возможности
- **Свободное рисование** — рисуйте от руки, линии автоматически отражаются
- **Кривые Безье** — создавайте гладкие кривые с визуальными контрольными точками
- **От 1 до 8 осей симметрии** — создавайте узоры любой сложности
- **Поворот осей** — угол от 0° до 180° с шагом 15°

## Системные требования

- Windows 10/11
- .NET 8.0 Runtime

## Установка и запуск

```bash
# Клонирование репозитория
git clone <repository-url>
cd Symmetric

# Восстановление зависимостей
dotnet restore

# Сборка и запуск
dotnet run --project Symmetric/Symmetric.csproj
```

## Использование

### Горячие клавиши

| Комбинация | Действие |
|------------|----------|
| `Ctrl+N` | Очистить холст |
| `Ctrl+S` | Сохранить изображение |
| `Ctrl+Z` | Отменить последнее действие |
| `B` | Переключить режим кривых Безье |
| `ПКМ` | Отменить текущую операцию |

## Архитектура проекта

```
Symmetric/
├── Symmetric.sln
├── README.md
└── Symmetric/
    ├── Symmetric.csproj
    ├── App.xaml / App.xaml.cs
    ├── Controls/
    │   └── SymmetryCanvas.cs       # Кастомный холст с поддержкой Безье
    ├── Models/
    │   ├── BrushColor.cs           # Модель цвета кисти
    │   ├── DrawingStroke.cs        # Модель штриха
    │   └── SymmetrySettings.cs     # Настройки симметрии
    ├── Services/
    │   ├── IImageExportService.cs  # Интерфейс экспорта
    │   └── ImageExportService.cs   # Сервис сохранения PNG
    ├── Utils/
    │   ├── Constants.cs            # Константы приложения
    │   ├── ObservableObject.cs     # Базовый класс INPC
    │   └── RelayCommand.cs         # Реализация ICommand
    ├── ViewModels/
    │   └── MainViewModel.cs        # Главная ViewModel
    ├── Views/
    │   ├── MainWindow.xaml         # Главное окно
    │   └── MainWindow.xaml.cs
    └── Resources/
        └── Styles.xaml             # Стили и ресурсы
```

## Принцип работы симметрии

При N осях симметрии холст делится на 2N секторов. Каждый штрих:
1. **Поворачивается** на углы `(360°/N) × k` для k = 0, 1, ..., N-1
2. **Отражается** относительно каждой оси симметрии

Это создаёт эффект калейдоскопа с полной симметрией.

## Лицензия

MIT License
