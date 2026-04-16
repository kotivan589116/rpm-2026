var express = require('express');
const Item = require('../models/requests');
var router = express.Router();

router.get('/', async (req, res) => {
  const masters = await Item.getAllMasters();
  res.render('masters', { masters });
});

router.post('/add', async (req, res) => {
  const appointmentId = await Item.createAppointment(req.body);
  res.redirect(`/user/appointment/add/${appointmentId}`);
});

router.post('/search', async (req, res) => {
  const masters = await Item.searchMasters(req.body);
  res.render('masters', { masters });
});

module.exports = router;