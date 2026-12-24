using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Ascon.Pilot.SDK;

namespace TaskTypeReminderObjTypePoruch
{
    [Export(typeof(IObjectChangeProcessor))]
    public class TaskValidatorHandler : IObjectChangeProcessor
    {
        public bool ProcessChanges(IEnumerable<DataObjectChange> changes, IObjectModifier modifier)
        {
            foreach (var change in changes)
            {
                // Проверяем только новые создаваемые объекты
                if (change.Old != null || change.New == null)
                    continue;

                string typeName = change.New.Type?.Name;

                // 1. Фильтр по типам задач (начинаются с "task_")
                if (string.IsNullOrEmpty(typeName) ||
                    !typeName.StartsWith("task_", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // 2. ПРОВЕРКА НАЛИЧИЯ АТРИБУТА: Пропускаем задачи, у которых нет атрибута "typeTask"
                bool hasVidZadaniyaAttribute = change.New.Type.Attributes != null &&
                    change.New.Type.Attributes.Any(a => string.Equals(a.Name, "typeTask", StringComparison.OrdinalIgnoreCase));

                if (!hasVidZadaniyaAttribute)
                    continue;

                // Извлекаем атрибуты
                change.New.Attributes.TryGetValue("code", out var projectValue);
                change.New.Attributes.TryGetValue("typeTask", out var vidZadaniyaValue);

                var projectValues = ExtractValues(projectValue);
                projectValues.Remove("00000000-0000-0000-0000-000000000000");

                // Если в задаче заполнено поле "Номер объекта" (project)
                if (projectValues.Count > 0)
                {
                    var vidZadaniyaValues = ExtractValues(vidZadaniyaValue);
                    vidZadaniyaValues.Remove("00000000-0000-0000-0000-000000000000");

                    // ...но НЕ заполнено поле "Вид задания" (typeTask)
                    if (vidZadaniyaValues.Count == 0)
                    {
                        throw new OperationCanceledException(
                            "ОШИБКА СОЗДАНИЯ ЗАДАЧИ:\n" +
                            "Необходимо заполнить поле \"Вид поручения\"!\n\n" +
                            "Заполнение этого поля является обязательным для заданий с привязанным номером объекта."
                        );
                    }
                }
            }

            return true;
        }

        private static HashSet<string> ExtractValues(object rawValue)
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (rawValue == null)
                return result;

            if (rawValue is System.Collections.IEnumerable enumerable && !(rawValue is string))
            {
                foreach (var item in enumerable)
                {
                    if (item != null)
                    {
                        string val = item.ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(val))
                            result.Add(val);
                    }
                }
            }
            else
            {
                string val = rawValue.ToString().Trim();
                if (!string.IsNullOrWhiteSpace(val))
                    result.Add(val);
            }

            return result;
        }
    }
}