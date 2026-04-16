var express = require('express');
const Item = require('../models/requests');
const User = require('../models/user');
const multer = require('multer');
const path = require('path');
const fs = require('fs');
var router = express.Router();

// Настройка multer для загрузки файлов
const storage = multer.diskStorage({
    destination: function (req, file, cb) {
        const uploadDir = path.join(process.cwd(), 'public/img/avatars');
        // Создаем директорию, если её нет
        if (!fs.existsSync(uploadDir)) {
            fs.mkdirSync(uploadDir, { recursive: true });
        }
        cb(null, uploadDir);
    },
    filename: function (req, file, cb) {
            const timestamp = Date.now();
            const ext = path.extname(file.originalname);
            const filename = `avatar-${req.user.id}-${timestamp}${ext}`;
            cb(null, filename);
        }
    });

const fileFilter = (req, file, cb) => {
    const allowedTypes = /jpeg|jpg|png|webp/;
    const extname = allowedTypes.test(path.extname(file.originalname).toLowerCase());
    const mimetype = allowedTypes.test(file.mimetype);
    
    if (mimetype && extname) {
        return cb(null, true);
    } else {
        cb(new Error('Только изображения!'));
    }
};

const upload = multer({ 
    storage: storage,
    limits: { fileSize: 5 * 1024 * 1024 }, // 5MB лимит
    fileFilter: fileFilter
});

router.get('/', async (req, res) => {
    const profile = await Item.getProfile(req.user.id);
    const role = req.user.role;
    res.render('profile', { profile, role });
});

router.post('/update', upload.single('avatar'), async (req, res) => {
    const id = req.user.id;
    let { ava, name, login, b_date, phone, password } = req.body;
    // Получаем старый профиль до изменений
    const oldProfile = await Item.getProfile(id);
    
    // Если загружен новый аватар
    if (req.file) {
        // Удаляем старый файл аватара, если он существует и это не дефолтный аватар
        if (oldProfile.ava && oldProfile.ava !== '/img/ava.png') {
             const oldAvatarPath = path.join(process.cwd(), 'public', oldProfile.ava);
            if (fs.existsSync(oldAvatarPath)) {
                fs.unlinkSync(oldAvatarPath);
            }
        }
        
        // Сохраняем путь к новому аватару
        ava = '/img/avatars/' + req.file.filename;
    } else {
        // Если новый файл не загружен, сохраняем старый путь к аватару
        ava = oldProfile.ava;
    }
    
    // Обновляем профиль
    if (password && password.trim() !== '') {
        await Item.updateProfileWithPassword(id, ava, name, login, b_date, phone, password);
        const token = await User.generateToken(id);
        res.cookie('token', token, { 
            httpOnly: true,
            maxAge: 30 * 24 * 60 * 60 * 1000
        });
    } else {
        await Item.updateProfileWithoutPassword(id, ava, name, login, b_date, phone);
    }
    
    // Редирект в зависимости от роли
    if(req.user.role === "admin") {
        res.redirect('/admin/profile');
    } else if(req.user.role === "master") {
        res.redirect('/master/profile');
    } else if(req.user.role === "client") {
        res.redirect('/user/profile');
    }
});

module.exports = router;