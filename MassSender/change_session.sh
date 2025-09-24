#!/bin/bash

# Скрипт для смены активной сессии

echo "📱 Доступные сессии:"
echo ""

# Читаем файл с сессиями и показываем доступные
if [ -f "sessions/sessions.txt" ]; then
    grep -v "^#" sessions/sessions.txt | grep -v "^$" | cut -d'=' -f1 | while read session; do
        if [ ! -z "$session" ]; then
            echo "  - $session"
        fi
    done
else
    echo "❌ Файл sessions/sessions.txt не найден!"
    exit 1
fi

echo ""
read -p "Введите имя сессии для активации: " session_name

# Проверяем, существует ли сессия
if grep -q "^$session_name=" sessions/sessions.txt; then
    echo "$session_name" > active_session.txt
    echo "✅ Сессия '$session_name' активирована!"
    echo "📱 Теперь программа будет использовать эту сессию для рассылки."
else
    echo "❌ Сессия '$session_name' не найдена в конфигурации!"
    exit 1
fi
