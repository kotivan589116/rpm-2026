var express = require('express');
const User = require('../../models/user');
const Item = require('../../models/requests');
var router = express.Router();

router.get('/', async (req, res) => {
  const users = await Item.getAllUsers();
  const currentUserId = req.user.id;
  res.render('admin/users', { users, currentUserId });
});

router.post('/delete/:id', async (req, res) => {
  await Item.deletelUser(req.params.id);
  res.redirect('/admin/users');
});

router.post('/add', async (req, res) => {
  const { login, password, role, specialty } = req.body;
  
  const userId = await User.create(login, password, role);
  
  if (role === 'master' && specialty && specialty.trim() !== '') {
    await Item.addMasterProfile(userId, specialty);
  }
  
  res.redirect('/admin/users');
});

router.post('/edit', async (req, res) => {
  const { id, login, password, role, specialty } = req.body;
  
  const oldUser = await Item.getUserById(id);
  if (password && password.trim() !== '') {
    await Item.updateWithPassword(id, login, role, password);
  } else {
    await Item.updateWithoutPassword(id, login, role);
  }
  
  if (role === 'master') {
    if (specialty && specialty.trim() !== '') {
      await Item.updateOrCreateMasterProfile(id, specialty);
    }
  } else {
    if (oldUser.role === 'master') {
      await Item.deleteMasterProfile(id);
    }
  }
  
  res.redirect('/admin/users');
});

module.exports = router;