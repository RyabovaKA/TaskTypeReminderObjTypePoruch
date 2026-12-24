# TaskTypeReminderObjTypePoruch — Расширение для Pilot-ICE Enterprise

**TaskTypeReminderObjTypePoruch** — это пользовательское расширение (плагин) для системы **Pilot-ICE Enterprise**, которое блокирует создание задачи (в том числе задач внутри процесса), если заполнен **«№ объекта»**, но не заполнено поле **«Вид поручения»**.

## Основная информация
- **Название:** TaskTypeReminderObjTypePoruch
- **Версия:** 1.0.0.0
- **Размер:** 632 КБ
- **Тип:** Extension (`Ascon.Pilot.SDK`)

## Логика работы
1. **Проверка при создании задачи:**  
   При попытке выдать/создать задачу (включая задачи внутри процесса) расширение проверяет, заполнено ли поле **«№ объекта»** (например, `18.09 / Вит`).
2. **Блокировка сохранения:**  
   Если **«№ объекта»** указан, а поле **«Вид поручения»** оставлено пустым, плагин **не даёт создать задачу** и выводит сообщение об ошибке:
   > **ОШИБКА СОЗДАНИЯ ЗАДАЧИ:**  
   > Необходимо заполнить поле "Вид поручения"!  
   > Заполнение этого поля является обязательным для заданий с привязанным номером объекта.
3. **Особенность реализации:**  
   Предупреждение внедрено напрямую в текст ошибки исключения, чтобы не задваивать всплывающие окна.

---

# TaskTypeReminderObjTypePoruch — Pilot-ICE Enterprise Extension

**TaskTypeReminderObjTypePoruch** is a custom extension (plugin) for **Pilot-ICE Enterprise** that prevents creating a task (including tasks inside a workflow/process) if the **"№ объекта"** (Object Number) field is filled in while **"Вид поручения"** (Assignment Type) is empty.

## Overview
- **Name:** TaskTypeReminderObjTypePoruch
- **Version:** 1.0.0.0
- **Size:** 632 KB
- **Type:** Extension (`Ascon.Pilot.SDK`)

## How It Works
1. **Validation on Task Creation:**  
   When the user attempts to create/assign a task (including tasks within a process), the extension checks whether the **"№ объекта"** (Object Number) field is filled in (e.g., `18.09 / Вит`).
2. **Blocking Creation:**  
   If **"№ объекта"** is specified and **"Вид поручения"** (Assignment Type) is empty, the plugin **blocks task creation** and displays an error dialog:
   > **ОШИБКА СОЗДАНИЯ ЗАДАЧИ:**  
   > Необходимо заполнить поле "Вид поручения"!  
   > Заполнение этого поля является обязательным для заданий с привязанным номером объекта.
3. **Implementation Note:**  
   The warning message is embedded directly into the exception error text to avoid showing duplicate popup dialogs.
