using System.IO;
using System.Text.Json;
using GameData;

namespace GameLab2
{
    // Сохранение и загрузка прогресса игрока в JSON через тот же интерфейс ISaveList<T>,
    // что и список противников в редакторе — только T здесь Player.
    internal class PlayerSaver : ISaveList<Player>
    {
        // Что именно пишем в файл. BigNumber храним строкой (через ToString),
        // потому что у него нет публичных свойств, которые понял бы JsonSerializer.
        private class PlayerSaveData
        {
            public int Lvl { get; set; } = 1;
            public string Gold { get; set; } = "0";
            public int CooldownLvl { get; set; } = 1;
            public int DefeatedCount { get; set; } = 0;
        }

        private readonly JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };

        public Player Load(string path)
        {
            if (!File.Exists(path))
                return new Player();

            string json = File.ReadAllText(path);
            PlayerSaveData? data = JsonSerializer.Deserialize<PlayerSaveData>(json, _options);
            if (data == null)
                return new Player();

            return new Player(data.Lvl, new BigNumber(data.Gold), data.CooldownLvl, data.DefeatedCount);
        }

        public void Save(Player player, string path)
        {
            PlayerSaveData data = new PlayerSaveData
            {
                Lvl = player.Lvl,
                Gold = player.Gold.ToString(),
                CooldownLvl = player.CooldownLvl,
                DefeatedCount = player.DefeatedCount
            };

            File.WriteAllText(path, JsonSerializer.Serialize(data, _options));
        }
    }
}
