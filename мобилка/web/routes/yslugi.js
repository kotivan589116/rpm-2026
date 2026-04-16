var express = require('express');
const Item = require('../models/requests');
var router = express.Router();

router.get('/', async (req, res) => {
  const services = await Item.getAllYslugi();
    const categories = await Item.getAllCategory();
  res.render('yslugi', { services, categories });
});

router.post('/add', async (req, res) => {
  const appointmentId = await Item.createAppointment(req.body);
  res.redirect(`/user/appointment/add/${appointmentId}`);
});

router.post('/search', async (req, res) => {
    const categories = await Item.getAllCategory();
  const services = await Item.searchServices(req.body);
  res.render('yslugi', { services, categories });
});

module.exports = router;