# BlueIDE: предложение по карточке Microsoft Store

Дата: 16.12.2026. Документ — черновик для проверки и публикации. Код и карточка не изменялись.

## 1. Сначала исправить основу

Тексты ниже рассчитаны на вариант **бесплатная база BlueIDE + один платный PRO**. По фактическим данным Partner Center первоочередной задачей стало исправление аварийности и двойной оплаты; если выбран более быстрый вариант «одно платное приложение со всеми функциями и Store-trial», этот черновик нужно адаптировать, а не публиковать дословно. До публикации этих текстов нужно:

1. Сделать базовую версию бесплатной в Partner Center либо выбрать платную модель и переписать разделы «Бесплатно/Цена» под неё. Нельзя одновременно писать «бесплатно устанавливается» и показывать $5.09 за установку.
2. Убедиться, что дополнение PRO опубликовано и продаётся; решить вопрос старых покупателей без второй оплаты.
3. Убрать «RSSI radar», «подсказки о расстоянии» и «no extra hardware needed», пока эти утверждения не подтверждены реальным интерфейсом и тестом. Вместо них — RSSI в dBm и честное описание сигнала.
4. Исправить ссылку на политику конфиденциальности и обновить сайт поддержки.
5. Публиковать скриншоты платных возможностей только после того, как соответствующая функция проходит приёмочный тест из основного отчёта.
6. Проверить заголовок на соответствие политике Microsoft Store: раздел 10.1.1 требует уникального названия без маркетингового/описательного текста и лишних ключевых слов. Текущее длинное название уже находится в зоне риска, а его одобрение в прошлом не гарантирует одобрение нового варианта. Для нового продукта безопаснее короткое уникальное имя `BlueIDE`; поисковые фразы выносить в краткое и полное описание, функции и допустимые поля ключевых слов.

Если остаётся платная база, в коротком описании и полном тексте заменить «Free» на «14-day trial, then one-time purchase», убрать отдельный PRO paywall и не использовать этот черновик дословно.

## 2. Английский листинг (основной)

### Title

Текущее длинное название уже даёт топ-1/2 по точным запросам в США, но именно из-за этого не стоит механически добавлять в него ещё слова: политика 10.1.1 ограничивает описательные и ключевые слова в title. Сначала проверить формулировку с поддержкой Microsoft Store.

Безопасная основа для нового продукта или после согласования с Store — **BlueIDE**. Если существующее одобренное длинное название решено сохранить, не расширять его. Вариант `BlueIDE: Bluetooth Serial Terminal, BLE Scanner & GATT Analyzer` — не рекомендация по умолчанию, а только поисковая гипотеза для отдельного теста после юридической/сертификационной проверки.

Поисковые задачи решать в первую очередь через краткое описание, полный текст и сценарии использования, а не через дальнейшее раздувание названия.

### Short description

**Bluetooth SPP terminal, BLE scanner and GATT explorer for Windows. Start with the free terminal; PRO adds GATT tools, command sequences and log export.**

### Full description

BlueIDE is a Windows desktop workbench for engineers who debug Bluetooth devices. Use it as a Classic Bluetooth SPP/RFCOMM terminal for boards and serial modules, or switch to the BLE tools to inspect nearby devices, GATT services and characteristics.

It is a developer tool, not a Bluetooth audio manager or headset companion app.

**FREE TERMINAL AND SCANNER**

- Scan nearby Bluetooth Classic and BLE devices. Filter by name or MAC, hide nameless devices, sort by RSSI, name or last seen, and mark favorites.
- Pair and unpair Classic devices, open SPP connections and optionally reconnect after a dropped link.
- Send and receive UTF-8 text or HEX over RFCOMM/SPP. Choose the line ending, reuse command history, and follow color-coded TX/RX traffic.
- Save command presets and import or export them as a file.
- Use light, dark or system theme and a compact device-list layout.

**BLUEIDE PRO — 14-DAY TRIAL**

- BLE GATT explorer: browse services, characteristics and descriptors; read values, write to writable characteristics and subscribe to notifications.
- Turn saved commands into repeatable command sequences for checks you run often.
- Use the built-in RFCOMM echo endpoint for client-side loopback checks.
- Export BLE traffic logs to TXT or CSV for a bug report or test record.

**HOW PRO WORKS**

BlueIDE is free to install and use as a Bluetooth terminal. The PRO trial starts the first time you open a PRO tool and lasts 14 days. After the trial, one in-app purchase unlocks the PRO tools permanently for your Microsoft Store account. No subscription is required. Your saved presets remain yours.

**REQUIREMENTS AND LIMITS**

- Windows 10 version 1809 (build 17763) or later, or Windows 11. x86, x64 and ARM64 packages are included.
- A Bluetooth adapter is required on the PC. Classic terminal functions require a device that exposes RFCOMM/SPP; pairing rules depend on the device and Windows.
- BLE functions require a device that exposes GATT services. Device behavior varies by firmware, adapter and Windows driver.
- RSSI is a radio signal reading, not a calibrated distance. Walls, antenna orientation and interference affect it. BlueIDE does not promise an exact range in metres.
- The echo endpoint requires a Bluetooth adapter and a separate RFCOMM client connection; it is not a simulated USB serial port.

**PRIVACY**

No BlueIDE account is required. Bluetooth traffic and logs stay on your PC unless you export them. The app does not send Bluetooth payloads to the developer.

### Product features (bullet list)

1. Scan Bluetooth Classic and BLE devices with RSSI in dBm
2. Filter by name or MAC, sort by RSSI/name/last seen, mark favorites
3. Pair, connect and optionally auto-reconnect Classic SPP devices
4. Send and receive UTF-8 or HEX over RFCOMM/SPP
5. Configure line endings, reuse history and review TX/RX traffic
6. Save, import and export command presets
7. [PRO] Browse BLE GATT services, characteristics and descriptors
8. [PRO] Read GATT values, write data and subscribe to notifications
9. [PRO] Run saved commands as repeatable sequences
10. [PRO] RFCOMM echo endpoint for client-side loopback checks
11. [PRO] Export BLE traffic logs to TXT or CSV
12. Windows 10/11, x86/x64/ARM64; English, Russian and other localized UI

### Search phrases / keywords

Не вставлять списком в description и не повторять чужие бренды в title. Использовать как реальные пользовательские формулировки для текста и, если поле доступно в Partner Center, для поисковых фраз:

`bluetooth serial terminal`, `bluetooth terminal for windows`, `bluetooth spp`, `rfcomm terminal`, `ble scanner`, `gatt analyzer`, `ble gatt`, `hex terminal`, `serial debug assistant`, `arduino bluetooth terminal`, `esp32 serial monitor`, `hc-05 terminal`, `hm-10 ble`.

Бренды Arduino/ESP32/HC-05/HM-10 упоминать только как примеры совместимых устройств в описании, не в названии и не как знак партнёрства.

### What's new — шаблон после реализации исправлений

Не публиковать как описание уже сделанного, пока изменения не вышли. После релиза:

> This update makes BlueIDE simpler to buy and more dependable in real hardware work:
> • One clear licensing model: the terminal is free; PRO is a single purchase.
> • Purchased PRO remains available offline and is easier to restore.
> • More reliable Classic reconnect and BLE GATT writes/notifications.
> • Clearer, localized error messages.
> • Updated English and Russian Store screenshots and a corrected privacy link.

## 3. Русский листинг

### Название

Предпочтительно по политике — короткое брендовое **BlueIDE**. Если сохранять одобренное длинное русское название, не добавлять в него новые ключевые слова. Стилистически более естественный вариант **BlueIDE: Bluetooth-терминал, BLE-сканер и GATT-анализатор** — кандидат только после проверки на соответствие требованиям к названию.

Текущее русское название выглядит как склейка ключевых слов с заглавными буквами и может привлекать внимание проверки на keyword stuffing. Если Store разрешит более естественную формулировку, проверить позиции по `bluetooth терминал`, `ble сканер`, `gatt анализатор`; если нет — оставить одобренное название и усиливать текст описания и русские скриншоты.

### Краткое описание

**Bluetooth-терминал SPP, BLE-сканер и GATT-анализатор для Windows. Бесплатный терминал; PRO добавляет GATT-инструменты, сценарии команд и экспорт журналов.**

### Полное описание

BlueIDE — настольная мастерская для инженеров, которые отлаживают Bluetooth-устройства на Windows. Используйте приложение как терминал Classic Bluetooth SPP/RFCOMM для плат и последовательных модулей или переключитесь на BLE-инструменты, чтобы изучить устройства поблизости, GATT-сервисы и характеристики.

Это инструмент разработчика, а не менеджер аудиогарнитур и не приложение для управления Bluetooth-колонками.

**БЕСПЛАТНЫЙ ТЕРМИНАЛ И СКАНЕР**

- Сканируйте находящиеся рядом устройства Bluetooth Classic и BLE. Фильтруйте по имени или MAC-адресу, скрывайте безымянные устройства, сортируйте по RSSI, имени или времени обнаружения, добавляйте в избранное.
- Сопрягайте и отменяйте сопряжение Classic-устройств, открывайте SPP-подключения и при желании включайте переподключение после обрыва.
- Отправляйте и принимайте текст UTF-8 или HEX через RFCOMM/SPP. Выбирайте конец строки, используйте историю команд и следите за цветным журналом TX/RX.
- Сохраняйте пресеты команд, импортируйте и экспортируйте их в файл.
- Выбирайте светлую, тёмную или системную тему и компактное отображение списка устройств.

**BLUEIDE PRO — 14 ДНЕЙ ПРОБНО**

- GATT-анализатор BLE: просмотр сервисов, характеристик и дескрипторов; чтение значений, запись в доступные для записи характеристики и подписка на уведомления.
- Последовательный запуск сохранённых команд для повторяющихся проверок.
- Встроенная RFCOMM-точка эха для проверки клиентского подключения методом петли.
- Экспорт журнала BLE-трафика в TXT или CSV для отчёта об ошибке или протокола испытаний.

**КАК РАБОТАЕТ PRO**

BlueIDE можно бесплатно установить и использовать как Bluetooth-терминал. Пробный период PRO начинается при первом открытии PRO-инструмента и длится 14 дней. После него одна покупка в приложении навсегда открывает PRO-функции для вашей учётной записи Microsoft Store. Подписка не нужна. Сохранённые пресеты остаются у вас.

**ТРЕБОВАНИЯ И ОГРАНИЧЕНИЯ**

- Windows 10 версии 1809 (сборка 17763) или новее либо Windows 11. В пакет входят x86, x64 и ARM64.
- На ПК необходим Bluetooth-адаптер. Для Classic-терминала нужно устройство с поддержкой RFCOMM/SPP; порядок сопряжения зависит от устройства и Windows.
- Для BLE-функций нужны GATT-сервисы на устройстве. Поведение зависит от прошивки, адаптера и драйвера Windows.
- RSSI — уровень радиосигнала, а не откалиброванное расстояние. На него влияют стены, ориентация антенны и помехи. BlueIDE не обещает точную дальность в метрах.
- Для эхо-точки нужны Bluetooth-адаптер и отдельное RFCOMM-клиентское подключение; это не виртуальный USB-COM-порт.

**КОНФИДЕНЦИАЛЬНОСТЬ**

Учётная запись BlueIDE не требуется. Bluetooth-трафик и журналы остаются на вашем ПК, пока вы сами их не экспортируете. Приложение не отправляет Bluetooth-данные разработчику.

### Возможности для поля «Свойства продукта»

- Сканирование Classic и BLE с RSSI в dBm
- Фильтр по имени/MAC, сортировка, избранное
- Сопряжение, подключение и дополнительное автопереподключение SPP
- Терминал RFCOMM/SPP: UTF-8 и HEX, история, окончания строк, журнал TX/RX
- Пресеты команд: сохранение, импорт, экспорт
- [PRO] BLE GATT: сервисы, характеристики, дескрипторы
- [PRO] Чтение, запись и подписка на уведомления GATT
- [PRO] Последовательности сохранённых команд
- [PRO] RFCOMM-эхо для проверки клиента
- [PRO] Экспорт BLE-журнала в TXT/CSV

### Поисковые фразы

`bluetooth терминал`, `bluetooth терминал windows`, `bluetooth com порт`, `bluetooth последовательный порт`, `ble сканер`, `gatt анализатор`, `ble gatt`, `rfcomm spp`, `hex терминал`, `arduino bluetooth`, `esp32 bluetooth`, `hc-05`, `hm-10`.

## 4. Что убрать или изменить в текущей карточке

| Сейчас | Проблема | Замена |
|---|---|---|
| `Smart Bluetooth scanner and dynamic RSSI radar` | Радара и динамической визуализации в интерфейсе нет; скриншот показывает список | Заголовок о сканере/списке и уровне RSSI либо сначала реализовать график сигнала |
| `proximity hints`, `~N m` | Оценка по одному RSSI с фиксированными Tx=-59 и n=2 без калибровки; в помещении вводит в заблуждение | Показывать RSSI в dBm; если оставлять оценку — явно «очень грубая оценка, не расстояние», без метров |
| `Bluetooth echo server … no extra hardware needed` | Нужен Bluetooth-адаптер и клиент; текущий сервер не побайтово прозрачен | «RFCOMM echo endpoint for client-side loopback checks» + требования; после исправления raw echo |
| `Command macros and scripts` | Сейчас это запуск всех пресетов; DSL только линейный и ограниченный | До усиления: «saved commands as repeatable sequences»; после — честно описать редактор сценариев |
| `Free to install` при цене $5.09 | Прямое противоречие в момент покупки | Сначала сделать базу Free; до этого не использовать слово Free |
| `PRO (14-day free trial)` при также активном Store-trial базы | Два пробных периода могут пересекаться | Один управляемый период и один paywall |
| 8 скриншотов = 4 сцены × 2 темы | Дубли занимают половину витрины | 6–8 разных рабочих сценариев, темы не дублировать |
| На английском GATT-скриншоте русские подписи | Выглядит как незавершённая локализация | Полностью английский UI для EN; для каждого языка — свой полный комплект |
| Hero art с шестерёнками | Не относится к продукту, выглядит как чужой стоковый шаблон | Новый брендовый визуал и реальное окно BlueIDE |
| Policy открывается карточкой Store | Пользователь не получает политику | Прямой URL политики в приложении и Partner Center |

## 5. Раскадровка скриншотов

Восемь изображений ниже — не обязательный максимум, а последовательность продажи. Первые четыре показывают основной бесплатный/платный сценарий, остальные раскрывают ценность. Тёмная/светлая тема — это вариант оформления, а не два разных слайда.

| № | Что показываем | Английская подпись | Русская подпись | Условие публикации |
|---|---|---|---|---|
| 1 | Подключённый Classic-терминал с реальным обменом: видны TX/RX, текст и HEX, заполненный журнал | `Bluetooth SPP terminal for Windows` | `Bluetooth-терминал SPP для Windows` | Сначала исправить противоречия на экране; убрать пустую правую панель |
| 2 | Сканер Classic+BLE: несколько различимых устройств, RSSI, фильтры; без слова «радар» | `Find Classic and BLE devices. Compare RSSI.` | `Находите Classic- и BLE-устройства. Сравнивайте RSSI.` | Убрать «метры» или явно пометить как rough estimate |
| 3 | GATT: дерево сервисов и характеристик, читаемое значение, единый язык | `Inspect GATT services and characteristics.` | `Изучайте сервисы и характеристики GATT.` | EN-снимок без русских подписей |
| 4 | GATT-операции: Read/Write/Notify, состояние и результат; подпись не «low-level», если это стандартные сервисы | `Read, write and subscribe to notifications.` | `Читайте, записывайте и подписывайтесь на уведомления.` | После проверки write-with/without-response и уведомлений |
| 5 | Редактор/запуск последовательности команд: шаги, задержка, результат | `Turn saved commands into repeatable checks.` | `Превращайте сохранённые команды в повторяемые проверки.` | Только после `await` отправки, задержек и статуса |
| 6 | Экспортированный журнал: таблица/файл с временем, направлением и HEX/ASCII | `Export traffic logs to TXT or CSV.` | `Экспортируйте журнал трафика в TXT или CSV.` | После расширения экспорта на RFCOMM, если это заявлено |
| 7 | RFCOMM-эхо: клиент подключён, виден сырой обмен без `ECHO:` | `Check RFCOMM clients with a built-in echo endpoint.` | `Проверяйте RFCOMM-клиенты на встроенной эхо-точке.` | После raw echo и теста с отдельным клиентом |
| 8 | Пресеты/избранное/профили или настройки: сохранённые команды готовы к следующей сессии | `Keep commands and devices ready for the next session.` | `Сохраняйте команды и устройства для следующей сессии.` | Если профили ещё не реализованы — показать только реальные пресеты/избранное |

Требования к исполнению:

- 1920×1080 как сейчас; готовить мастер в более высоком разрешении под требования Partner Center. Текст и элементы UI должны читаться на превью размером с карточку.
- Один язык на изображение. Лучше реальный Windows-интерфейс с реальным hardware-обменом; если используется демо-данные, они не должны имитировать противоречивое состояние вроде «Disconnected» одновременно с «Client connected».
- Заголовок — одна мысль, 4–8 слов, одинаковый шрифт и отступы на всех слайдах. Не дублировать одну сцену ради светлой темы.
- Все подписи заполнить в Partner Center для каждого языка. Проверить русскую страницу: сейчас на ней те же изображения, что и на английской.
- Не обещать точное расстояние, «мгновенное подключение к любой гарнитуре» или универсальную совместимость со всеми модулями.

## 6. Hero art, poster art и иконка

**Hero art.** Сейчас это серые шестерёнки с чужими пиктограммами. Заменить на визуал в палитре иконки: тёмно-синий `#0F172A`, голубой акцент `#38BDF8`/`#22D3EE`, белый текст. Композиция: слева крупный заголовок `Debug Bluetooth devices. On your PC.` или русский `Отладка Bluetooth-устройств на вашем ПК`, ниже одна строка `Classic SPP terminal · BLE scanner · GATT explorer`; справа — наклонённое/крупное реальное окно приложения с подключённым терминалом либо связка «плата → Bluetooth → ПК». Без стоковых шестерёнок, облаков и абстрактных людей. Текст не размещать мелко внизу.

**Poster art.** Сейчас это маленькая иконка на белом поле. Сделать тёмную фирменную плитку с крупной иконкой/сигналом и достаточным контрастом в малом размере; проверить, как выглядит рядом с конкурентами в списке Store.

**Иконка.** Текущий знак с символом Bluetooth и расходящимися волнами цельный, его можно сохранить. Но слово radar и обещание радара лучше убрать из текста: иконка тогда останется метафорой сигнала, а не обещанием конкретного экрана. Если в продукте появится честный график RSSI, визуал иконки и скриншота можно связать.

## 7. Порядок изменений и проверка эффекта

1. **Сначала цена/лицензия и приватность.** Без этого заголовок и картинки будут вести пользователя в тот же конфликт.
2. **Потом hero и первые два скриншота.** Это самое заметное изменение витрины; остальные изображения можно заменить тем же обновлением, если готовы.
3. **Потом description/features.** Убрать неподтверждённые обещания, добавить требования и аудиторию. На английском title пока не менять.
4. **Отдельно русский листинг.** Сначала русские скриншоты, подписи и описание; заголовок менять только после проверки на соответствие политике Store и не одновременно с другими правками.
5. **Английский title не раздувать.** Текущее длинное название уже рискованно с точки зрения правила об уникальном названии без лишних описательных слов; добавлять `Serial` или другие ключи без согласования с Store не нужно. Замерять показы, просмотры карточки, установки, первый успешный контакт и покупки, а не только суммарные скачивания.

При нынешнем малом объёме один-два покупателя создают шум, а сезонные колебания выглядят как эффект правки. Поэтому изменения лучше группировать по этапам и сравнивать сопоставимые периоды; малые точечные A/B-тесты без достаточной выборки не дадут надёжного вывода.
