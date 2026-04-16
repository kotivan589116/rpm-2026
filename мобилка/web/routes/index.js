var express = require('express');
const Item = require('../models/requests');
var router = express.Router();

router.get('/', async (req, res) => {
  const masters = await Item.getAllMasters();
  const services = await Item.getAllYslugi();
  res.render('index', { masters, services});
});

module.exports = router;