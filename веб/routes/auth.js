const express = require('express');
const router = express.Router();
const User = require('../models/user');
const { requireAuth } = require('../middleware/auth.middleware');

// Обработка входа
// Обработка входа
router.post('/login', async (req, res) => {
    try {
        const { login, password } = req.body;
        
        // Проверяем наличие пользователя
        const user = await User.findByLogin(login);
        if (!user) {
            return res.status(401).json({ error: 'Неверный логин или пароль', success: false });
        }
  
        // Проверяем пароль
        const isMatch = await User.comparePassword(password, user.password);
        if (!isMatch) {
            return res.status(401).json({ error: 'Неверный логин или пароль', success: false });
        }
  
        // Генерируем токен и устанавливаем куки
        const token = await User.generateToken(user.id);
        res.cookie('token', token, { 
            httpOnly: true,
            maxAge: 30 * 24 * 60 * 60 * 1000 // 30 дней
        });
  
        let redirectUrl;
        switch(user.role) {
            case 'admin':
                redirectUrl = '/admin/profile';
                break;
            case 'master':
                redirectUrl = '/master/profile';
                break;
            case 'client':
                redirectUrl = '/user/profile';
                break;
            default:
                redirectUrl = '/';
        }
        
        // Отправляем JSON ответ
        return res.json({ 
            success: true, 
            redirectUrl: redirectUrl,
            role: user.role 
        });
  
    } catch (error) {
        res.status(500).json({ error: 'Ошибка при авторизации', success: false });
    }
});

// Обработка регистрации
router.post('/register', async (req, res) => {
    try {
        const { login, password, role } = req.body;
        
        // Проверяем существование пользователя
        const existingUser = await User.findByLogin(login);
        if (existingUser) {
            return res.status(400).json({ error: 'Пользователь с таким логином уже существует', success: false });
        }
  
        // Создаем нового пользователя
        const userId = await User.create(login, password, role || 'client');
        
        // Автоматически авторизуем пользователя после регистрации
        const token = await User.generateToken(userId);
        res.cookie('token', token, { 
            httpOnly: true,
            maxAge: 30 * 24 * 60 * 60 * 1000 // 30 дней
        });
        
        const user = await User.findById(userId);
        
        // Определяем URL для редиректа
        let redirectUrl;
        switch(user.role) {
            case 'admin':
                redirectUrl = '/admin/profile';
                break;
            case 'master':
                redirectUrl = '/master/profile';
                break;
            case 'client':
                redirectUrl = '/user/profile';
                break;
            default:
                redirectUrl = '/';
        }
        
        return res.json({ 
            success: true, 
            redirectUrl: redirectUrl,
            role: user.role 
        });
  
    } catch (error) {
        res.status(500).json({ error: 'Ошибка при регистрации', success: false });
    }
});
  
  // Выход из системы
  router.get('/logout', requireAuth, (req, res) => {
    res.clearCookie('token');
    res.redirect('/');
  });
  
  module.exports = router;