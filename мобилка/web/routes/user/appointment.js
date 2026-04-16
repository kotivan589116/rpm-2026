var express = require('express');
const Item = require('../../models/requests');
var router = express.Router();

// Middleware для проверки принадлежности записи пользователю
const checkAppointmentOwnership = async (req, res, next) => {
  try {
    const appointmentId = req.params.id;
    const appointment = await Item.getByIdAppointment(appointmentId);
    
    if (!appointment) {
      return res.status(404).send('Запись не найдена');
    }
    
    // Если user_id не null и не равен текущему пользователю
    if (appointment.user_id !== null && appointment.user_id !== req.user.id) {
      return res.status(403).send('У вас нет доступа к этой записи');
    }
    
    // Если user_id === null, запись доступна для редактирования
    req.appointment = appointment;
    next();
  } catch (error) {
    console.error('Ошибка проверки доступа:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
};

// Middleware для проверки прав на редактирование (только свои записи)
const checkAppointmentEditPermission = async (req, res, next) => {
  try {
    const appointmentId = req.params.id;
    const appointment = await Item.getByIdAppointment(appointmentId);
    
    if (!appointment) {
      return res.status(404).send('Запись не найдена');
    }
    
    // Проверяем, что запись принадлежит текущему пользователю
    if (appointment.user_id !== req.user.id) {
      return res.status(403).send('Вы можете редактировать только свои записи');
    }
    
    req.appointment = appointment;
    next();
  } catch (error) {
    console.error('Ошибка проверки прав на редактирование:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
};
router.post('/select-ysluga/:id/search', checkAppointmentOwnership, async (req, res) => {
  const services = await Item.searchServices(req.body);
  const categories = await Item.getAllCategory();
  res.render('user/s-yslugi', { appointment: req.appointment, services, categories });
});
router.post('/select-master/:id/search', checkAppointmentOwnership, async (req, res) => {
  const masters = await Item.searchMasters(req.body);
  const reviews = await Item.getReviewsById(req.params.id);
  res.render('user/s-masers', { appointment: req.appointment, masters, reviews });
});
// Главная страница со списком записей (только свои записи)
router.get('/', async (req, res) => {
  try {
    const appointments = await Item.getAllAppointment(req.user.id);
    res.render('user/appointment', { appointments });
  } catch (error) {
    console.error('Ошибка получения записей:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Создание новой записи
router.post('/add', async (req, res) => {
  try {
    // Добавляем user_id к данным записи
    const appointmentData = {
      ...req.body,
      user_id: req.user.id
    };
    const appointmentId = await Item.createAppointment(appointmentData);
    res.redirect(`/user/appointment/add/${appointmentId}`);
  } catch (error) {
    console.error('Ошибка создания записи:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Удаление записи (только свои)
router.post('/delete/:id', checkAppointmentEditPermission, async (req, res) => {
  try {
    await Item.deleteAppointment(req.params.id);
    res.redirect(`/user/appointment/`);
  } catch (error) {
    console.error('Ошибка удаления записи:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Добавление отзыва
router.post('/add/review', async (req, res) => {
  try {
    await Item.createReviews(req.body);
    res.redirect(`/user/appointment`);
  } catch (error) {
    console.error('Ошибка создания отзыва:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Просмотр деталей записи (с проверкой доступа)
router.get('/add/:id', checkAppointmentOwnership, async (req, res) => {
  try {
    res.render('user/add-appointment', { appointment: req.appointment });
  } catch (error) {
    console.error('Ошибка получения деталей записи:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Обновление записи (только свои)
router.post('/add/:id', checkAppointmentEditPermission, async (req, res) => {
  try {
    const service_id = req.appointment.service_id;
    await Item.updateAppointment(req.params.id, { service_id: service_id });
    res.redirect(`/user/appointment`);
  } catch (error) {
    console.error('Ошибка обновления записи:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Выбор мастера (с проверкой доступа)
router.get('/select-master/:id', checkAppointmentOwnership, async (req, res) => {
  try {
    let masters;
    if (req.appointment && req.appointment.service_id) {
      masters = await Item.getServicesMaster(req.appointment.service_id);
    } else {
      masters = await Item.getAllMasters();
    }
    
    res.render('user/s-masers', { appointment: req.appointment, masters });
  } catch (error) {
    console.error('Ошибка получения списка мастеров:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Обновление мастера (только свои)
router.post('/select-master/:id', checkAppointmentEditPermission, async (req, res) => {
  try {
    await Item.updateAppointmentMaster(req.params.id, req.body);
    res.redirect(`/user/appointment/add/${req.params.id}`);
  } catch (error) {
    console.error('Ошибка обновления мастера:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Удаление мастера (только свои)
router.post('/dselect-master/:id', checkAppointmentEditPermission, async (req, res) => {
  try {
    await Item.deleteAppointmentMaster(req.params.id);
    res.redirect(`/user/appointment/add/${req.params.id}`);
  } catch (error) {
    console.error('Ошибка удаления мастера:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Выбор услуги (с проверкой доступа)
router.get('/select-ysluga/:id', checkAppointmentOwnership, async (req, res) => {
  const categories = await Item.getAllCategory();
  try {
    let services;
    if (req.appointment && req.appointment.master_id) {
      services = await Item.getMasterServices(req.appointment.master_id);
    } else {
      services = await Item.getAllYslugi();
    }
    res.render('user/s-yslugi', { appointment: req.appointment, services, categories});
  } catch (error) {
    console.error('Ошибка получения списка услуг:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Обновление услуги (только свои)
router.post('/select-ysluga/:id', checkAppointmentEditPermission, async (req, res) => {
  try {
    await Item.updateAppointmentService(req.params.id, req.body);
    res.redirect(`/user/appointment/add/${req.params.id}`);
  } catch (error) {
    console.error('Ошибка обновления услуги:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Удаление услуги (только свои)
router.post('/dselect-ysluga/:id', checkAppointmentEditPermission, async (req, res) => {
  try {
    await Item.deleteAppointmentService(req.params.id);
    res.redirect(`/user/appointment/add/${req.params.id}`);
  } catch (error) {
    console.error('Ошибка удаления услуги:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Выбор даты (с проверкой доступа)
router.get('/select-date/:id', checkAppointmentOwnership, async (req, res) => {
  try {
    res.render('user/calendar', { appointment: req.appointment });
  } catch (error) {
    console.error('Ошибка открытия календаря:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Обновление даты (только свои)
router.post('/select-date/:id', checkAppointmentEditPermission, async (req, res) => {
  try {
    await Item.updateAppointmentDate(req.params.id, req.body);
    res.redirect(`/user/appointment/add/${req.params.id}`);
  } catch (error) {
    console.error('Ошибка обновления даты:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

// Удаление даты (только свои)
router.post('/dselect-date/:id', checkAppointmentEditPermission, async (req, res) => {
  try {
    await Item.deleteAppointmentDate(req.params.id, req.body);
    res.redirect(`/user/appointment/add/${req.params.id}`);
  } catch (error) {
    console.error('Ошибка удаления даты:', error);
    res.status(500).send('Внутренняя ошибка сервера');
  }
});

router.get('/select-master/master-info/:id', async (req, res) => {
  const master = await Item.getMasterById(req.params.id);
  const reviews = await Item.getReviewsById(req.params.id);
  res.render('reviews', { master, reviews });
});

module.exports = router;