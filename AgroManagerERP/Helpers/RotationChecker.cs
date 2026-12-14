using AgroManagerERP.Data;

namespace AgroManagerERP.Helpers
{
    public enum RotationStatus
    {
        Allowed,    // порушень немає
        Warning,    // та сама культура минулого року, але повтор не заборонено
        Blocked     // та сама культура минулого року, повтор заборонено в довіднику
    }

    /// <summary>
    /// Перевірка правил сівозміни та площі посіву (річна модель планування).
    /// </summary>
    public static class RotationChecker
    {
        public const string BlockedMessage =
            "Порушення правила сівозміни. На вибраному полі у попередньому році вже вирощувалася ця культура. Оберіть іншу культуру.";

        /// <param name="excludeSeasonId">id запису, який редагується (0 для нового), щоб не враховувати його самого</param>
        public static RotationStatus CheckRotation(int plotId, int cropId, int year, int excludeSeasonId, out string message)
        {
            message = "";

            // Кроки 4–5: чи була ця культура на цьому полі в попередньому році (скасовані посіви не враховуються)
            decimal previousCount = DbConnectionHelper.ScalarDecimal(
                "SELECT COUNT(*) FROM crop_seasons " +
                "WHERE plot_id = @plot AND crop_id = @crop AND season_year = @prevYear " +
                "AND season_status <> 'Скасовано' AND season_id <> @self",
                DbConnectionHelper.Param("@plot", plotId),
                DbConnectionHelper.Param("@crop", cropId),
                DbConnectionHelper.Param("@prevYear", year - 1),
                DbConnectionHelper.Param("@self", excludeSeasonId));

            if (previousCount == 0)
                return RotationStatus.Allowed;

            // Крок 6: ознака заборони повторного вирощування з довідника культур
            decimal noRepeat = DbConnectionHelper.ScalarDecimal(
                "SELECT no_repeat_next FROM crop_catalog WHERE crop_id = @crop",
                DbConnectionHelper.Param("@crop", cropId));

            if (noRepeat == 1)
            {
                message = BlockedMessage;
                return RotationStatus.Blocked;
            }

            // Крок 7: для інших культур — лише попередження
            message = "У " + (year - 1) + " році на цьому полі вже вирощувалася ця культура.\n" +
                      "Повторний посів не заборонено, але не рекомендується.\n\nЗберегти план попри попередження?";
            return RotationStatus.Warning;
        }

        // Площа посіву не більша за площу поля, і сума активних посівів сезону теж не більша
        public static bool CheckArea(int plotId, int year, decimal area, int excludeSeasonId, out string message)
        {
            message = "";
            decimal plotArea = DbConnectionHelper.ScalarDecimal(
                "SELECT area_ha FROM land_plots WHERE plot_id = @plot", DbConnectionHelper.Param("@plot", plotId));

            if (area > plotArea)
            {
                message = "Площа посіву (" + area.ToString("N2") + " га) перевищує площу поля (" + plotArea.ToString("N2") + " га).";
                return false;
            }

            decimal usedArea = UsedArea(plotId, year, excludeSeasonId);
            if (usedArea + area > plotArea)
            {
                message = "Сумарна площа активних посівів поля у " + year + " році перевищить площу поля.\n" +
                          "Уже заплановано: " + usedArea.ToString("N2") + " га, вільно: " + (plotArea - usedArea).ToString("N2") + " га.";
                return false;
            }
            return true;
        }

        // Площа, вже зайнята активними (не скасованими) посівами в сезоні
        public static decimal UsedArea(int plotId, int year, int excludeSeasonId)
        {
            return DbConnectionHelper.ScalarDecimal(
                "SELECT COALESCE(SUM(sown_area_ha), 0) FROM crop_seasons " +
                "WHERE plot_id = @plot AND season_year = @year AND season_status <> 'Скасовано' AND season_id <> @self",
                DbConnectionHelper.Param("@plot", plotId),
                DbConnectionHelper.Param("@year", year),
                DbConnectionHelper.Param("@self", excludeSeasonId));
        }
    }
}
