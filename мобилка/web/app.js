var createError = require('http-errors');
var express = require('express');
var path = require('path');
var cookieParser = require('cookie-parser');
var logger = require('morgan');
const { requireAuth, setUserRole, checkRole } = require('./middleware/auth.middleware'); // Добавляем middleware
const authRouter = require('./routes/auth');

var indexRouter = require('./routes/index');
var mastersRouter = require('./routes/masters');
var yslugiRouter = require('./routes/yslugi');
var appointmentRouterUser = require('./routes/user/appointment');
var profileRouter = require('./routes/user/profile');

var app = express();

// view engine setup
app.set('views', path.join(__dirname, 'views'));
app.set('view engine', 'ejs');

app.use(logger('dev'));
app.use(express.json());
app.use(express.urlencoded({ extended: false }));
app.use(cookieParser());
app.use(express.static(path.join(__dirname, 'public')));

app.use('/', authRouter); // Подключаем роутер аутентификации
app.use('/masters', requireAuth, mastersRouter);
app.use('/yslugi', requireAuth, yslugiRouter);
app.use('/user/appointment', requireAuth, appointmentRouterUser);
app.use('/user/profile', requireAuth, profileRouter);

app.get('/', async (req, res, next) => {
  if (req.cookies && req.cookies.token) {
    return res.redirect('/masters');
  }
  next();
});

app.use('/', indexRouter); 

// catch 404 and forward to error handler
app.use(function(req, res, next) {
  next(createError(404));
});

// error handler
app.use(function(err, req, res, next) {
  // set locals, only providing error in development
  res.locals.message = err.message;
  res.locals.error = req.app.get('env') === 'development' ? err : {};

  // render the error page
  res.status(err.status || 500);
  res.render('error');
});

module.exports = app;
