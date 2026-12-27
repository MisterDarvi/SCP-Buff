using System;
using System.Collections.Generic;

namespace SCPBuff.Localization
{
    public static class Lang
    {
        public static readonly string[] Codes = { "en", "ru", "fr", "pt", "de", "pl" };

        private static int _index;

        public static readonly Dictionary<string, string[]> Texts = new Dictionary<string, string[]>
        {
            ["description"] = new[]
            {
                "Configure role HP, Hume Shield and god mode",
                "Настройка HP, Hume Shield и бессмертия ролей",
                "Configurer les PV, le Hume Shield et l'invincibilité des rôles",
                "Configurar HP, Hume Shield e invencibilidade das funções",
                "HP, Hume Shield und Unverwundbarkeit der Rollen einstellen",
                "Ustawienia HP, Hume Shield i nieśmiertelności ról",
            },

            ["plugin_disabled"] = new[]
            {
                "SCPBuff is disabled.",
                "Плагин SCPBuff выключен.",
                "SCPBuff est désactivé.",
                "O SCPBuff está desativado.",
                "SCPBuff ist deaktiviert.",
                "SCPBuff jest wyłączony.",
            },

            ["no_permission"] = new[]
            {
                "Missing permission: {0}",
                "Нет прав: {0}",
                "Permission manquante : {0}",
                "Sem permissão: {0}",
                "Fehlende Berechtigung: {0}",
                "Brak uprawnienia: {0}",
            },

            ["usage"] = new[]
            {
                "Usage: scpbuff {0}",
                "Использование: scpbuff {0}",
                "Utilisation : scpbuff {0}",
                "Uso: scpbuff {0}",
                "Verwendung: scpbuff {0}",
                "Użycie: scpbuff {0}",
            },

            ["command_error"] = new[]
            {
                "Error, see the server console.",
                "Ошибка, подробности в консоли сервера.",
                "Erreur, consultez la console du serveur.",
                "Erro, veja a consola do servidor.",
                "Fehler, siehe Serverkonsole.",
                "Błąd, sprawdź konsolę serwera.",
            },

            ["command_exception"] = new[]
            {
                "Command error: {0}",
                "Ошибка команды: {0}",
                "Erreur de commande : {0}",
                "Erro no comando: {0}",
                "Befehlsfehler: {0}",
                "Błąd komendy: {0}",
            },

            ["usage_list"] = new[]
            {
                "list — all configured roles",
                "list — все настроенные роли",
                "list — tous les rôles configurés",
                "list — todas as funções configuradas",
                "list — alle konfigurierten Rollen",
                "list — wszystkie skonfigurowane role",
            },

            ["usage_status"] = new[]
            {
                "status <role>",
                "status <роль>",
                "status <rôle>",
                "status <função>",
                "status <Rolle>",
                "status <rola>",
            },

            ["usage_hp"] = new[]
            {
                "hp <roles|all> <number>",
                "hp <роли|all> <число>",
                "hp <rôles|all> <nombre>",
                "hp <funções|all> <número>",
                "hp <Rollen|all> <Zahl>",
                "hp <role|all> <liczba>",
            },

            ["usage_hs"] = new[]
            {
                "hs <roles|all> <number> — 0 = game default from next spawn",
                "hs <роли|all> <число> — 0 = значение игры со следующего спавна",
                "hs <rôles|all> <nombre> — 0 = valeur du jeu dès la prochaine apparition",
                "hs <funções|all> <número> — 0 = valor do jogo no próximo spawn",
                "hs <Rollen|all> <Zahl> — 0 = Spielstandard ab dem nächsten Spawn",
                "hs <role|all> <liczba> — 0 = wartość z gry od następnego odrodzenia",
            },

            ["usage_god"] = new[]
            {
                "god <roles|all> <on/off>",
                "god <роли|all> <on/off>",
                "god <rôles|all> <on/off>",
                "god <funções|all> <on/off>",
                "god <Rollen|all> <on/off>",
                "god <role|all> <on/off>",
            },

            ["usage_enable"] = new[]
            {
                "enable <roles|all>",
                "enable <роли|all>",
                "enable <rôles|all>",
                "enable <funções|all>",
                "enable <Rollen|all>",
                "enable <role|all>",
            },

            ["usage_disable"] = new[]
            {
                "disable <roles|all>",
                "disable <роли|all>",
                "disable <rôles|all>",
                "disable <funções|all>",
                "disable <Rollen|all>",
                "disable <role|all>",
            },

            ["usage_reset"] = new[]
            {
                "reset <roles|all> — restore config values",
                "reset <роли|all> — вернуть значения из конфига",
                "reset <rôles|all> — restaurer les valeurs de la config",
                "reset <funções|all> — restaurar os valores da configuração",
                "reset <Rollen|all> — Werte aus der Konfiguration wiederherstellen",
                "reset <role|all> — przywróć wartości z konfiguracji",
            },

            ["usage_reload"] = new[]
            {
                "reload — reread overrides.txt and apply",
                "reload — перечитать overrides.txt и применить",
                "reload — relire overrides.txt et appliquer",
                "reload — reler overrides.txt e aplicar",
                "reload — overrides.txt neu laden und anwenden",
                "reload — wczytaj ponownie overrides.txt i zastosuj",
            },

            ["unknown_role"] = new[]
            {
                "Unknown role: {0}. See: scpbuff list",
                "Неизвестная роль: {0}. Список: scpbuff list",
                "Rôle inconnu : {0}. Voir : scpbuff list",
                "Função desconhecida: {0}. Veja: scpbuff list",
                "Unbekannte Rolle: {0}. Siehe: scpbuff list",
                "Nieznana rola: {0}. Zobacz: scpbuff list",
            },

            ["protected_role"] = new[]
            {
                "{0} is a system role and cannot be changed.",
                "Роль {0} служебная, менять её нельзя.",
                "{0} est un rôle système et ne peut pas être modifié.",
                "{0} é uma função de sistema e não pode ser alterada.",
                "{0} ist eine Systemrolle und kann nicht geändert werden.",
                "{0} to rola systemowa i nie można jej zmienić.",
            },

            ["no_role"] = new[]
            {
                "No role specified.",
                "Не указана роль.",
                "Aucun rôle indiqué.",
                "Nenhuma função indicada.",
                "Keine Rolle angegeben.",
                "Nie podano roli.",
            },

            ["list_header"] = new[]
            {
                "Roles (0 = game default):",
                "Роли (0 = значение игры):",
                "Rôles (0 = valeur du jeu) :",
                "Funções (0 = valor do jogo):",
                "Rollen (0 = Spielstandard):",
                "Role (0 = wartość z gry):",
            },

            ["system_mark"] = new[]
            {
                "system",
                "служебная",
                "système",
                "sistema",
                "System",
                "systemowa",
            },

            ["invalid_value"] = new[]
            {
                "Invalid value: {0}",
                "Неверное значение: {0}",
                "Valeur invalide : {0}",
                "Valor inválido: {0}",
                "Ungültiger Wert: {0}",
                "Nieprawidłowa wartość: {0}",
            },

            ["saved"] = new[]
            {
                "Saved {0} = {1}: {2}",
                "Сохранено {0} = {1}: {2}",
                "Enregistré {0} = {1} : {2}",
                "Guardado {0} = {1}: {2}",
                "Gespeichert {0} = {1}: {2}",
                "Zapisano {0} = {1}: {2}",
            },

            ["on_or_off"] = new[]
            {
                "Specify on or off.",
                "Укажите on или off.",
                "Indiquez on ou off.",
                "Indique on ou off.",
                "Gib on oder off an.",
                "Podaj on lub off.",
            },

            ["god_on"] = new[]
            {
                "God mode enabled: {0}",
                "Бессмертие включено: {0}",
                "Invincibilité activée : {0}",
                "Invencibilidade ativada: {0}",
                "Unverwundbarkeit aktiviert: {0}",
                "Nieśmiertelność włączona: {0}",
            },

            ["god_off"] = new[]
            {
                "God mode disabled: {0}",
                "Бессмертие выключено: {0}",
                "Invincibilité désactivée : {0}",
                "Invencibilidade desativada: {0}",
                "Unverwundbarkeit deaktiviert: {0}",
                "Nieśmiertelność wyłączona: {0}",
            },

            ["roles_on"] = new[]
            {
                "Roles enabled: {0}",
                "Роли включены: {0}",
                "Rôles activés : {0}",
                "Funções ativadas: {0}",
                "Rollen aktiviert: {0}",
                "Role włączone: {0}",
            },

            ["roles_off"] = new[]
            {
                "Roles disabled: {0}",
                "Роли выключены: {0}",
                "Rôles désactivés : {0}",
                "Funções desativadas: {0}",
                "Rollen deaktiviert: {0}",
                "Role wyłączone: {0}",
            },

            ["reset_done"] = new[]
            {
                "Reset: {0}",
                "Сброшено: {0}",
                "Réinitialisé : {0}",
                "Reposto: {0}",
                "Zurückgesetzt: {0}",
                "Zresetowano: {0}",
            },

            ["reload_done"] = new[]
            {
                "Changes reloaded and applied.",
                "Изменения перечитаны и применены.",
                "Modifications rechargées et appliquées.",
                "Alterações recarregadas e aplicadas.",
                "Änderungen neu geladen und angewendet.",
                "Zmiany wczytane i zastosowane.",
            },

            ["spawn_error"] = new[]
            {
                "Spawn error: {0}",
                "Ошибка при спавне: {0}",
                "Erreur à l'apparition : {0}",
                "Erro no spawn: {0}",
                "Fehler beim Spawn: {0}",
                "Błąd przy odrodzeniu: {0}",
            },

            ["role_replaced"] = new[]
            {
                "{0}: role {1} is disabled, gave {2}",
                "{0}: роль {1} выключена, выдана {2}",
                "{0} : le rôle {1} est désactivé, {2} attribué",
                "{0}: a função {1} está desativada, atribuída {2}",
                "{0}: Rolle {1} ist deaktiviert, {2} vergeben",
                "{0}: rola {1} jest wyłączona, przydzielono {2}",
            },

            ["load_failed"] = new[]
            {
                "Could not read {0}: {1}",
                "Не удалось прочитать {0}: {1}",
                "Impossible de lire {0} : {1}",
                "Não foi possível ler {0}: {1}",
                "{0} konnte nicht gelesen werden: {1}",
                "Nie można odczytać {0}: {1}",
            },

            ["save_failed"] = new[]
            {
                "Could not save {0}: {1}",
                "Не удалось сохранить {0}: {1}",
                "Impossible d'enregistrer {0} : {1}",
                "Não foi possível guardar {0}: {1}",
                "{0} konnte nicht gespeichert werden: {1}",
                "Nie można zapisać {0}: {1}",
            },

            ["imported"] = new[]
            {
                "Settings imported from the old version.",
                "Настройки из старой версии перенесены.",
                "Paramètres de l'ancienne version importés.",
                "Definições da versão antiga importadas.",
                "Einstellungen der alten Version übernommen.",
                "Zaimportowano ustawienia ze starej wersji.",
            },

            ["import_failed"] = new[]
            {
                "Could not import old settings: {0}",
                "Не удалось перенести старые настройки: {0}",
                "Impossible d'importer les anciens paramètres : {0}",
                "Não foi possível importar as definições antigas: {0}",
                "Alte Einstellungen konnten nicht übernommen werden: {0}",
                "Nie udało się zaimportować starych ustawień: {0}",
            },
        };

        public static bool Use(string code)
        {
            var index = Array.IndexOf(Codes, (code ?? string.Empty).Trim().ToLowerInvariant());
            _index = Math.Max(index, 0);
            return index >= 0;
        }

        public static string Get(string key, params object[] args)
        {
            if (!Texts.TryGetValue(key, out var texts))
                return key;

            return args.Length == 0 ? texts[_index] : string.Format(texts[_index], args);
        }
    }
}
