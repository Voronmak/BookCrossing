using BookCrossing.Infrastructure;
using BookCrossing.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// Хранит данные и команды окна «О программе»
/// </summary>
public sealed class AboutViewModel : ViewModelBase
{
    private readonly IDialogService dialogService;

    /// <summary>
    /// Тема курсового проекта
    /// </summary>
    public string ProjectTitle =>
        "Разработка информационной системы буккроссинга BookCrossing";

    /// <summary>
    /// ФИО исполнителя курсового проекта
    /// </summary>
    public string AuthorSurname => "Трегубова Вероника Александровна";

    /// <summary>
    /// Название приложения
    /// </summary>
    public string ApplicationName => "BookCrossing";

    /// <summary>
    /// Версия приложения
    /// </summary>
    public string Version => "1.0.0";

    /// <summary>
    /// Описание назначения приложения
    /// </summary>
    public string Description =>
        "Приложение для обмена книгами между пользователями.";

    /// <summary>
    /// Перечень основных возможностей приложения
    /// </summary>
    public string Features =>
        "Ведение личной библиотеки, поиск книг, отправка и обработка заявок на обмен, " +
        "история обменов, отзывы, уведомления и модерация.";

    /// <summary>
    /// Используемые технологии
    /// </summary>
    public string Technologies =>
        "C#, .NET 8, WPF, MVVM, Entity Framework Core, SQL Server.";

    /// <summary>
    /// Команда закрытия окна
    /// </summary>
    public RelayCommand CloseCommand { get; }

    /// <summary>
    /// Создаёт модель представления окна «О программе»
    /// </summary>
    public AboutViewModel(IDialogService dialogService)
    {
        this.dialogService = dialogService;

        CloseCommand = new RelayCommand(
            _ => this.dialogService.CloseCurrent());
    }
}
