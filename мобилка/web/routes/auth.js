const express = require('express');
const router = express.Router();
const User = require('../models/user');
const { requireAuth } = require('../middleware/auth.middleware');

// Страница входа
router.get('/login', (req, res) => {
  // Если пользователь уже авторизован, перенаправляем на главную
  if (req.cookies.token) {
    return res.redirect('/masters');
  }
  res.render('login', { 
    error: null 
  });
});

// Обработка входа
router.post('/login', async (req, res) => {
  try {
    const { login, password } = req.body;
    
    // Проверяем наличие пользователя
    const user = await User.findByLogin(login);
    if (!user) {
      return res.status(401).render('login', {
        title: 'Вход в систему',
        error: 'Неверный логин или пароль'
      });
    }

    // Проверяем пароль
    const isMatch = await User.comparePassword(password, user.password);
    if (!isMatch) {
      return res.status(401).render('login', {
        title: 'Вход в систему',
        error: 'Неверный логин или пароль'
      });
    }

    // Генерируем токен и устанавливаем куки
    const token = await User.generateToken(user.id);
    res.cookie('token', token, { 
      httpOnly: true,
      maxAge: 30 * 24 * 60 * 60 * 1000 // 30 дней
    });

  
    return res.redirect('/user/profile');

  } catch (error) {
    console.error(error);
    res.status(500).render('login', {
      title: 'Вход в систему',
      error: 'Ошибка при авторизации'
    });
  }
});

// Страница регистрации
router.get('/register', (req, res) => {
  // Если пользователь уже авторизован, перенаправляем на главную
  if (req.cookies.token) {
    return res.redirect('/masters');
  }
  res.render('register', { 
    title: 'Регистрация',
    error: null,
    roles: ['client'] // Доступные роли при регистрации
  });
});

// Обработка регистрации
router.post('/register', async (req, res) => {
  try {
    const { login, password, role } = req.body;
    
    // Проверяем существование пользователя
    const existingUser = await User.findByLogin(login);
    if (existingUser) {
      return res.status(400).render('register', {
        title: 'Регистрация',
        error: 'Пользователь с таким логином уже существует',
        roles: ['client']
      });
    }

    // Создаем нового пользователя
    const userId = await User.create(login, password, role || 'client');
    
    // Автоматически авторизуем пользователя после регистрации
    const token = await User.generateToken(userId);
    res.cookie('token', token, { 
      httpOnly: true,
      maxAge: 30 * 24 * 60 * 60 * 1000 // 30 дней
    });

    // Перенаправляем на главную страницу для его роли
    res.redirect('/user/profile');

  } catch (error) {
    console.error(error);
    res.status(500).render('register', {
      title: 'Регистрация',
      error: 'Ошибка при регистрации',
      roles: ['client']
    });
  }
});

router.get('/logout', requireAuth, (req, res) => {
  res.clearCookie('token');
  res.set('Clear-Site-Data', '"cookies"');
  res.redirect('/login');
});

module.exports = router;