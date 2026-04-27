@echo off
echo ========================================
echo   🚀 Pushing Mileage Calculator to GitHub
echo ========================================

:: Initialize Git
if not exist .git (
    echo [1/5] Initializing Git...
    git init
) else (
    echo [1/5] Git already initialized.
)

:: Add Files
echo [2/5] Staging files...
git add .

:: Commit
echo [3/5] Committing changes...
git commit -m "Initial commit: Professional Mileage Calculator Project Setup"

:: Set Branch and Remote
echo [4/5] Setting up remote...
git branch -M main
git remote add origin https://github.com/Mohmmad-Dilshan/Mileage-Calculator 2>nul
git remote set-url origin https://github.com/Mohmmad-Dilshan/Mileage-Calculator

:: Push
echo [5/5] Pushing to GitHub...
git push -u origin main

echo ========================================
echo   ✅ Done! Your project is now on GitHub.
echo ========================================
pause
