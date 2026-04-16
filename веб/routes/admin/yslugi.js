var express = require('express');
const Item = require('../../models/requests');
var router = express.Router();
const multer = require('multer');
const path = require('path');
const fs = require('fs');

// Configure multer for file uploads
const storage = multer.diskStorage({
    destination: function (req, file, cb) {
        const uploadDir = path.join(__dirname, '../../public/img/services');
        // Create directory if it doesn't exist
        if (!fs.existsSync(uploadDir)) {
            fs.mkdirSync(uploadDir, { recursive: true });
        }
        cb(null, uploadDir);
    },

    filename: function (req, file, cb) {
        const timestamp = Date.now();
        const ext = path.extname(file.originalname);
        const filename = `service-${req.user.id}-${timestamp}${ext}`;
        cb(null, filename);
    }
});

const upload = multer({ 
    storage: storage,
    limits: { fileSize: 5 * 1024 * 1024 }, // 5MB limit
    fileFilter: function (req, file, cb) {
        const allowedTypes = /jpeg|jpg|png|gif|webp/;
        const extname = allowedTypes.test(path.extname(file.originalname).toLowerCase());
        const mimetype = allowedTypes.test(file.mimetype);
        
        if (mimetype && extname) {
            return cb(null, true);
        } else {
             cb(new Error('Только изображения!'));
        }
    }
});

router.get('/', async (req, res) => {
    const masters = await Item.getAllMasters();
    const categories = await Item.getAllCategory();
    const services = await Item.getAllYslugi();
    for (let service of services) {
        service.selectedMasters = await Item.getServiceMasters(service.id);
    }
    res.render('admin/yslugi', { masters, services, categories });
});

router.post('/add', upload.single('image'), async (req, res) => {
    const { name, duration, description, price, master_id, category } = req.body;
    let image_url = null;
    
    if (req.file) {
        image_url = '/img/services/' + req.file.filename;
    }
    
    const service_id = await Item.createService(name, description, duration, price, category, image_url);
    
    if (Array.isArray(master_id)) {
        for (const masterId of master_id) {
            await Item.createServices({ master_id: masterId, service_id });
        }
    } else if (master_id) {
        await Item.createServices({ master_id, service_id });
    }

    res.redirect(`/admin/yslugi`);
});

router.post('/update', upload.single('image'), async (req, res) => {
    const { id, name, duration, description, price, master_id, category } = req.body;
    
    // Get current service to check existing image
    const currentService = await Item.getServiceById(id);
    
    // Если нет currentService, возможно сервис не найден
    if (!currentService) {
        return res.redirect('/admin/yslugi');
    }
    
    let image_url = currentService.image_url; // По умолчанию сохраняем старый путь
    
    // If new image uploaded, delete old one and set new path
    if (req.file) {
        // Delete old image if exists and it's not a default image
        if (currentService.image_url) {
            const oldImagePath = path.join(__dirname, '../../public', currentService.image_url);
            if (fs.existsSync(oldImagePath)) {
                fs.unlinkSync(oldImagePath);
            }
        }
        image_url = '/img/services/' + req.file.filename;
    }
    // Если новый файл НЕ загружен, image_url остается старым (currentService.image_url)
    
    await Item.updateService(id, name, description, duration, price, category, image_url);
    await Item.deleteServiceMasters(id);
    
    if (Array.isArray(master_id)) {
        for (const masterId of master_id) {
            await Item.createServices({ master_id: masterId, service_id: id });
        }
    } else if (master_id) {
        await Item.createServices({ master_id, service_id: id });
    }
    
    res.redirect('/admin/yslugi');
});

router.post('/delete/:id', async (req, res) => {
    // Get service to delete its image
    const service = await Item.getServiceById(req.params.id);
    if (service && service.image_url) {
        const imagePath = path.join(__dirname, '../../public', service.image_url);
        if (fs.existsSync(imagePath)) {
            fs.unlinkSync(imagePath);
        }
    }
    
    await Item.deleteService(req.params.id);
    res.redirect('/admin/yslugi');
});

module.exports = router;