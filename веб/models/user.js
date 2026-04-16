const pool = require('../config/db.config');
const bcrypt = require('bcrypt');
const { JWT_SECRET, JWT_EXPIRES_IN } = require('../config/auth.config');

class User {
static async create(login, password, role, specialty = null) {
    const hashedPassword = await bcrypt.hash(password, 10);
    const [result] = await pool.query(
        'INSERT INTO users (email, password, role, registration_date) VALUES (?, ?, ?, NOW())',
        [login, hashedPassword, role]
    );
    return result.insertId; // Возвращаем ID созданного пользователя
}

    static async findByLogin(login) {
        const [rows] = await pool.query('SELECT * FROM users WHERE email = ?', [login]);
        return rows[0];
    }

    static async findById(id) {
        const [rows] = await pool.query('SELECT id, email, role FROM users WHERE id = ?', [id]);
        return rows[0];
    }

    static async comparePassword(candidatePassword, hashedPassword) {
        return await bcrypt.compare(candidatePassword, hashedPassword);
    }

    static async generateToken(userId) {
        const jwt = require('jsonwebtoken');
        return jwt.sign({ id: userId }, JWT_SECRET, { expiresIn: JWT_EXPIRES_IN });
    }
}

module.exports = User;