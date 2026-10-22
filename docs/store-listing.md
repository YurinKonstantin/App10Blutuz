# BlueIDE Store Listing

## Positioning

BlueIDE is a Windows desktop tool for Bluetooth Classic serial work and BLE diagnostics.
Primary audience: ESP32, Arduino, HM-10, HC-05, Nordic, embedded, IoT, hardware QA, reverse engineering.

## Suggested Title

BlueIDE - Bluetooth Terminal, BLE Scanner & GATT Analyzer

## Short Description

Free Bluetooth terminal for Windows. Scan Classic and BLE devices, pair, send HEX or text over RFCOMM/SPP, and debug faster with presets. PRO adds GATT analyzer, echo server, and macros with a 14-day trial.

## Long Description

BlueIDE is a Bluetooth toolbox for Windows 10/11 focused on real device work, not toy demos.

Use it as a Bluetooth serial terminal for Classic RFCOMM/SPP modules, or switch to BLE analysis for GATT exploration and low-level diagnostics.

### Free features

- Scan nearby Bluetooth Classic and BLE devices
- Pair and reconnect to supported devices
- Send and receive UTF-8 text or HEX payloads
- Save command presets and reuse command history
- Filter devices by name or MAC address
- Run on Windows 10/11 across x86, x64, and ARM64

### BlueIDE PRO

- BLE GATT analyzer with services, characteristics, descriptors
- Read, write, notify, and inspect raw values
- Built-in Bluetooth echo server for loopback testing
- Command macros for repetitive workflows
- Traffic export for diagnostics and support cases

### Trial and purchase model

BlueIDE is free to install and use as a Bluetooth terminal.
PRO tools include a 14-day trial that starts when you first open a PRO feature.
After the trial, a one-time in-app purchase unlocks PRO permanently for the signed-in Microsoft account.

### Good fit for

- ESP32 and Arduino serial consoles
- HC-05 / HC-06 / HM-10 bring-up
- BLE sensor inspection
- Nordic UART and custom GATT workflows
- Manufacturing tests and field diagnostics

### Privacy

BlueIDE does not require account creation.
Bluetooth data stays on the device unless you explicitly export logs.

## Keywords To Cover In Listing

- bluetooth terminal
- ble scanner
- gatt analyzer
- rfcomm
- spp
- serial terminal
- esp32
- arduino
- hm-10
- hc-05
- nordic uart
- bluetooth debug
- bluetooth monitor

## Screenshot Plan

1. Devices + terminal with a real connected board
2. HEX terminal workflow
3. BLE analyzer with GATT tree open
4. Echo server scenario
5. Presets / macro workflow

## Compliance Checklist Before Submission

- Add a public privacy policy URL in Partner Center
- Keep free vs PRO scope explicit in listing
- Mention the 14-day PRO trial in the description
- Add support email / website
- Add submission note explaining `runFullTrust` for WinUI 3 desktop Bluetooth workflows

## Localization (2026-10-21)

- 18 languages: en-US, ru, de, es, fr, ja, pt-BR, zh-CN, zh-TW, it, ko, tr, pl, nl, id, vi, uk, hi.
- Listing texts (description, 7 features, short description, 7 keywords) live in `tools/store/*.json`.
- App strings: `tools/loc/*.txt` -> `py tools/build_packs.py` -> `tools/generate-locales.ps1`.
- Reserved names to use per language: `tools/names_to_reserve.txt` (plus the older en/ru/zh/de/ja/fr names).
- Keywords are generic (no third-party brands); Arduino/ESP32/HC-05 appear only once in the description.
