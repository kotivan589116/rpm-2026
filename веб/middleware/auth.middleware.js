const jwt = require('jsonwebtoken');
const User = require('../models/user');
const { JWT_SECRET } = require('../config/auth.config');

exports.requireAuth = async (req, res, next) => {
  try {
    let token;

    if (req.cookies.token) {
      token = req.cookies.token;
    } else if (req.headers.authorization && req.headers.authorization.startsWith('Bearer')) {
      token = req.headers.authorization.split(' ')[1];
    }

    if (!token) {
      return res.redirect('/');
    }

    const decoded = jwt.verify(token, JWT_SECRET);
    const user = await User.findById(decoded.id);

    if (!user) {
      res.clearCookie('token');
      return res.redirect('/');
    }

    req.user = user;
    next();
  } catch (error) {
    res.clearCookie('token');
    return res.redirect('/');
  }
};

exports.checkRole = (roles) => {
  return (req, res, next) => {
    if (!req.user) {
      return res.redirect('/');
    }

    // Если roles - массив, проверяем вхождение
    if (Array.isArray(roles)) {
      if (!roles.includes(req.user.role)) {
        return res.status(403).render('error', { 
          title: 'Доступ запрещен',
          message: 'У вас недостаточно прав для доступа к этой странице'
        });
      }
    } 
    // Если roles - строка, проверяем точное совпадение
    else if (req.user.role !== roles) {
      return res.status(403).render('error', { 
        title: 'Доступ запрещен',
        message: 'У вас недостаточно прав для доступа к этой странице'
      });
    }

    next();
  };
};

exports.setUserRole = async (req, res, next) => {
  try {
    const token = req.cookies.token;
    const decoded = jwt.verify(token, JWT_SECRET);
    const user = await User.findById(decoded.id);
    res.locals.userRole = user.role;
    next();
  } catch (error) {
    res.locals.userRole = null;
    next();
}
};