var createError = require('http-errors');
var express = require('express');
var path = require('path');
var cookieParser = require('cookie-parser');
var logger = require('morgan');
const { requireAuth, setUserRole, checkRole } = require('./middleware/auth.middleware'); // Добавляем middleware
const authRouter = require('./routes/auth');

var indexRouter = require('./routes/index');
var aboutRouter = require('./routes/about');
var contactsRouter = require('./routes/contacts');
var mastersRouter = require('./routes/masters');
var yslugiRouter = require('./routes/yslugi');


var profileRouter = require('./routes/profile');


var addUserRouterAdmin = require('./routes/admin/users');
var addYslugiRouterAdmin = require('./routes/admin/yslugi');

var appointmentRouterUser = require('./routes/user/appointment');

var yslugiRouterMaster = require('./routes/master/yslugi');

var app = express();

// view engine setup
app.set('views', path.join(__dirname, 'views'));
app.set('view engine', 'ejs');

app.use(logger('dev'));
app.use(express.json());
app.use(express.urlencoded({ extended: false }));
app.use(cookieParser());
app.use(express.static(path.join(__dirname, 'public')));
app.use(setUserRole);

app.use('/', authRouter); // Подключаем роутер аутентификации

app.use('/', indexRouter);
app.use('/about', aboutRouter);
app.use('/contacts', contactsRouter);
app.use('/masters', mastersRouter);
app.use('/yslugi', yslugiRouter);

app.use('/admin/users', requireAuth, checkRole(['admin']), addUserRouterAdmin);
app.use('/admin/yslugi', requireAuth, checkRole(['admin']), addYslugiRouterAdmin);
app.use('/admin/profile', requireAuth, checkRole(['admin']), profileRouter);

app.use('/user/appointment', requireAuth, checkRole(['client']), appointmentRouterUser);
app.use('/user/profile', requireAuth, checkRole(['client']), profileRouter);

app.use('/master/yslugi', requireAuth, checkRole(['master']), yslugiRouterMaster);
app.use('/master/profile', requireAuth, checkRole(['master']), profileRouter);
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
