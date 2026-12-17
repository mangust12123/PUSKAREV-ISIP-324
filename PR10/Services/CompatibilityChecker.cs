using System;
using System.Collections.Generic;
using System.Linq;
using PCBuilder.Models;

namespace PCBuilder.Services
{
    public static class CompatibilityChecker
    {
        public static List<string> CheckAllCompatibility(
            Component cpu, Component mobo, Component cooler,
            Component ram, Component gpu, Component psu, Component caseComp)
        {
            var issues = new List<string>();

            if (cpu != null && mobo != null && !SocketOk(cpu.Socket, mobo.Socket))
                issues.Add($"❌ Несовместимость сокета: процессор {cpu.Socket} не подходит к плате {mobo.Socket}");

            if (cooler != null && cpu != null && !string.IsNullOrEmpty(cpu.Socket) && !SocketOk(cooler.Socket, cpu.Socket))
                issues.Add($"❌ Кулер не поддерживает сокет {cpu.Socket}");

            if (mobo != null && caseComp != null && !FormFactorOk(mobo.FormFactor, caseComp.FormFactor))
                issues.Add($"❌ Материнская плата {mobo.FormFactor} не помещается в корпус {caseComp.FormFactor}");

            if (mobo != null && ram != null && !string.Equals(mobo.RamType, ram.RamType, StringComparison.OrdinalIgnoreCase))
                issues.Add($"❌ Тип памяти несовместим: плата {mobo.RamType}, память {ram.RamType}");

            if (psu != null && psu.PsuPower.HasValue)
            {
                int need = (gpu?.PowerConsumption ?? 0) + (cpu != null ? 65 : 0) + 50;
                if (psu.PsuPower < need)
                    issues.Add($"❌ Блок питания {psu.PsuPower}W не хватает (требуется ~{need}W)");
                else if (psu.PsuPower < need * 1.2)
                    issues.Add($"⚠️ Малый запас мощности БП: {psu.PsuPower}W при потреблении ~{need}W");
            }

            if (issues.Count == 0)
                issues.Add("✅ Все компоненты совместимы");

            return issues;
        }

        private static bool SocketOk(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return true;
            return a.Split('/').Any(x => x.Trim().Equals(b, StringComparison.OrdinalIgnoreCase));
        }

        private static bool FormFactorOk(string mobo, string caseF)
        {
            if (string.IsNullOrEmpty(mobo) || string.IsNullOrEmpty(caseF)) return true;
            return caseF.Equals("ATX", StringComparison.OrdinalIgnoreCase) ||
                   caseF.Equals(mobo, StringComparison.OrdinalIgnoreCase);
        }
    }
}