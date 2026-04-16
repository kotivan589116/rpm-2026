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
      // Редирект на главную с параметром ошибки
      return res.redirect('/?error=auth_required');
    }

    const decoded = jwt.verify(token, JWT_SECRET);
    const user = await User.findById(decoded.id);

    if (!user) {
      res.clearCookie('token');
      // Редирект на главную с параметром ошибки
      return res.redirect('/?error=user_not_found');
    }

    req.user = user;
    next();
  } catch (error) {
    res.clearCookie('token');
    // Редирект на главную с параметром ошибки
    return res.redirect('/?error=invalid_token');
  }
};

exports.checkRole = (roles) => {
  return (req, res, next) => {
    if (!req.user) {
      return res.redirect('/?error=auth_required');
    }

    if (Array.isArray(roles)) {
      if (!roles.includes(req.user.role)) {
        return res.redirect('/?error=access_denied');
      }
    } else if (req.user.role !== roles) {
      return res.redirect('/?error=access_denied');
    }

    next();
  };
};

exports.setUserRole = async (req, res, next) => {
  try {
    const token = req.cookies.token;
    if (!token) {
      res.locals.userRole = null;
      return next();
    }
    
    const decoded = jwt.verify(token, JWT_SECRET);
    const user = await User.findById(decoded.id);
    res.locals.userRole = user.role;
    next();
  } catch (error) {
    res.locals.userRole = null;
    next();
  }
};