var express = require('express');
const Item = require('../../models/requests');
var router = express.Router();

router.get('/', async (req, res) => {
  services = await Item.getServices(req.user.id);
  res.render('master/yslugi', {services});
});

router.post('/search', async (req, res) => {
    const categories = await Item.getAllCategory();
  const services = await Item.searchServices(req.body);
  res.render('master/add-yslugi', { services, categories });
});

router.get('/add', async (req, res) => {
  const allServices = await Item.getAllYslugi();
  const masterServices = await Item.getServices(req.user.id);
  const masterServiceIds = masterServices.map(s => s.service_id);
  const services = allServices.filter(service => !masterServiceIds.includes(service.id));
  const categories = await Item.getAllCategory();
  res.render('master/add-yslugi', { services, categories });
});

router.post('/add/:id', async (req, res) => {
  const master_id = req.user.id;
  const service_id = req.params.id;
  const data = { master_id, service_id };
  
  await Item.createServices(data);
  res.redirect('/master/yslugi/');
});

router.post('/delete/:id', async (req, res) => {
  await Item.deleteServices(req.params.id);
  res.redirect('/master/yslugi/');
});

module.exports = router;