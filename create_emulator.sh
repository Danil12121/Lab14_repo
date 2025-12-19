#!/bin/bash
echo "Установка необходимых компонентов..."
sdkmanager --install "system-images;android-34;google_apis;x86_64"
sdkmanager --install "platform-tools"
sdkmanager --install "platforms;android-34"

echo "Создание эмулятора..."
echo "" | avdmanager create avd -n "android34" -k "system-images;android-34;google_apis;x86_64" -d "pixel_5"

echo "Эмулятор создан! Запуск..."
emulator -avd android34 -no-audio -no-snapshot &
