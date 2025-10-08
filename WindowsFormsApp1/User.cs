using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherStationApp
{
    [Flags]
    public enum UserPermissions
    {
        None = 0,                                                                                    // 0b00000000 - нет прав
        Read = 1,                                                                                    // 0b00000001 - право на чтение
        Delete = 2,                                                                                  // 0b00000010 - право на удаление
        Execute = 4,                                                                                 // 0b00000100 - право на выполнение
        ManageInstruments = 8,                                                                       // 0b00001000 - право управлять приборами
        ManageUsers = 16,                                                                            // 0b00010000 - право управлять пользователями
        AddStations = 32,                                                                            // 0b00100000 - право Добавление станции
        Admin = Read | Delete | Execute | ManageInstruments | ManageUsers | AddStations,             // Все права
        Senior_weather_station_observer = Read | Delete | Execute | ManageInstruments | AddStations, // Все права кроме работы с пользователями
        Junior_weather_station_observer = Read | Execute | ManageInstruments                         // Права на просмотр Выполнение запуска и проведение тех обслуживания
    }

    public class User
    {
        public string Name { get; set; }
        public UserPermissions Permissions { get; set; }

        public bool HasPermission(UserPermissions permission)
        {
            return Permissions.HasFlag(permission);
        }

        public void AddPermission(UserPermissions permission)
        {
            Permissions |= permission;
        }

        public void RemovePermission(UserPermissions permission)
        {
            Permissions &= ~permission;
        }
    }
}
