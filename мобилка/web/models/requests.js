const pool = require('../config/db.config.js');
const bcrypt = require('bcrypt');

class Item {
    // ======= Search ======= 
    static async searchMasters(data) {
        const { searchQuery } = data;
        const [rows] = await pool.query(
            `
       SELECT 
    Users.*,
    master_profiles.type,
    master_profiles.rating
FROM Users
LEFT JOIN master_profiles ON Users.id = master_profiles.user_id
WHERE Users.name LIKE ? AND Users.role = 'master'
    `,
            [`%${searchQuery}%`]
        );
        return rows;
    }
    static async searchServices(data) {
        const { searchQuery } = data;
        const [rows] = await pool.query(
            `SELECT 
                id,
                name,
                description,
                price,
                category,
                image_url,
                CASE 
                    WHEN duration >= 60 AND duration % 60 = 0 THEN CONCAT(FLOOR(duration / 60), ' ч')
                    WHEN duration >= 60 THEN CONCAT(FLOOR(duration / 60), ' ч ', MOD(duration, 60), ' мин')
                    ELSE CONCAT(MOD(duration, 60), ' мин')
                END AS duration
            FROM Services 
            WHERE name LIKE ? OR description LIKE ? OR category LIKE ?`,
            [`%${searchQuery}%`, `%${searchQuery}%`, `%${searchQuery}%`]
        );
        return rows;
    }
    // ======= Global =======
    static async getAllMasters() {
       const [rows] = await pool.query(`
        SELECT 
            Users.*,
            master_profiles.type,
            master_profiles.rating
        FROM Users
        LEFT JOIN master_profiles ON Users.id = master_profiles.user_id
        WHERE Users.role = 'master'
    `);
        return rows;
    } 

    static async getAllServices() {
        const [rows] = await pool.query(`
            SELECT 
                ms.*,
                CASE 
                    WHEN s.duration >= 60 AND s.duration % 60 = 0 THEN CONCAT(FLOOR(s.duration / 60), ' ч')
                    WHEN s.duration >= 60 THEN CONCAT(FLOOR(s.duration / 60), ' ч ', MOD(s.duration, 60), ' мин')
                    ELSE CONCAT(MOD(s.duration, 60), ' мин')
                END AS duration
            FROM Master_service ms
            JOIN Services s ON ms.service_id = s.id
        `);
        return rows;
    }

    static async getAllYslugi() {
        const [rows] = await pool.query(`
            SELECT 
                id,
                name,
                description,
                price,
                category,
                image_url,
                CASE 
                    WHEN duration >= 60 AND duration % 60 = 0 THEN CONCAT(FLOOR(duration / 60), ' ч')
                    WHEN duration >= 60 THEN CONCAT(FLOOR(duration / 60), ' ч ', MOD(duration, 60), ' мин')
                    ELSE CONCAT(MOD(duration, 60), ' мин')
                END AS duration
            FROM Services
        `);
        return rows;
    }

    // ======= Appointment =======
    static async getAllAppointment(id) {
        const [rows] = await pool.query(`
        SELECT 
            a.*, 
            s.name as service_name,
            s.price as service_price,
            CASE 
                WHEN s.duration >= 60 AND s.duration % 60 = 0 THEN CONCAT(FLOOR(s.duration / 60), ' ч')
                WHEN s.duration >= 60 THEN CONCAT(FLOOR(s.duration / 60), ' ч ', MOD(s.duration, 60), ' мин')
                ELSE CONCAT(MOD(s.duration, 60), ' мин')
            END as service_duration,
            u.name as master_name,
            u.ava as master_avatar,
            mp.type as master_type,
            r.rating as review_rating,
            r.text as review_text
        FROM Appointments a
        LEFT JOIN Services s ON a.service_id = s.id
        LEFT JOIN Users u ON a.master_id = u.id AND u.role = 'master'
        LEFT JOIN master_profiles mp ON a.master_id = mp.user_id
        LEFT JOIN Reviews r ON a.id = r.appointment_id
        WHERE a.user_id = ?
        `,
        [id]
        );
        return rows;
    }

    static async createAppointment(data) {
        const { user_id, master_id, service_id, appointment_date, appointment_time, valid } = data;
        const [result] = await pool.query(
            'INSERT INTO Appointments (user_id, master_id, service_id, appointment_date, appointment_time, valid) VALUES (?, ?, ?, ?, ?, ?)',
            [user_id, master_id, service_id, appointment_date, appointment_time, '0']
        );
        return result.insertId;
    }

    static async createReviews(data) {
        const { appointment_id, rating, text } = data;
        const [result] = await pool.query(
            'INSERT INTO reviews (appointment_id, rating, text) VALUES (?, ?, ?)',
            [appointment_id, rating, text]
        );
        return result.insertId;
    }

    static async deleteAppointment(id) {
        await pool.query('DELETE FROM Appointments WHERE id = ?', [id]);
    }

    static async getByIdAppointment(id) {
        const [rows] = await pool.query(`
            SELECT 
                a.*, 
                s.name as service_name,
                CASE 
                    WHEN s.duration >= 60 AND s.duration % 60 = 0 THEN CONCAT(FLOOR(s.duration / 60), ' ч')
                    WHEN s.duration >= 60 THEN CONCAT(FLOOR(s.duration / 60), ' ч ', MOD(s.duration, 60), ' мин')
                    ELSE CONCAT(MOD(s.duration, 60), ' мин')
                END as service_duration,
                u.name as master_name,
                u.ava as master_avatar
            FROM Appointments a
            LEFT JOIN Services s ON a.service_id = s.id
            LEFT JOIN Users u ON a.master_id = u.id AND u.role = 'master'
            WHERE a.id = ?
        `, [id]);
        return rows[0];
    }

    static async updateAppointment(id, data) {
    const { service_id } = data;
    const [service] = await pool.query(
        'SELECT price FROM Services WHERE id = ?',
        [service_id]
    );
    const price = service[0].price;

    const [result] = await pool.query(
        'UPDATE Appointments SET valid = 1, for_payment = ? WHERE id = ?',
        [price, id]
    );
}

    static async updateAppointmentService(id, data) {
        const { service_id } = data;
        await pool.query(
            'UPDATE Appointments SET service_id = ? WHERE id = ?',
            [service_id, id]
        );
    }

    static async deleteAppointmentService(id) {
        await pool.query(
            'UPDATE Appointments SET service_id = NULL WHERE id = ?',
            [id]
        );
    }

    static async updateAppointmentMaster(id, data) {
        const { master_id } = data;
        await pool.query(
            'UPDATE Appointments SET master_id = ? WHERE id = ?',
            [master_id, id]
        );
    }

    static async deleteAppointmentMaster(id) {
        await pool.query(
            'UPDATE Appointments SET master_id = NULL WHERE id = ?',
            [id]
        );
    }

    static async getMasterServices(id) {
        const [rows] = await pool.query(
            `SELECT 
                ms.service_id as id, 
                ms.master_id, 
                s.name, 
                s.description, 
                s.price,
                CASE 
                    WHEN s.duration >= 60 AND s.duration % 60 = 0 THEN CONCAT(FLOOR(s.duration / 60), ' ч')
                    WHEN s.duration >= 60 THEN CONCAT(FLOOR(s.duration / 60), ' ч ', MOD(s.duration, 60), ' мин')
                    ELSE CONCAT(MOD(s.duration, 60), ' мин')
                END as duration
             FROM master_service ms
             JOIN Services s ON ms.service_id = s.id
             WHERE ms.master_id = ?`,
            [id]
        );
        return rows;
    }
    static async getMasterById(id) {
       const [rows] = await pool.query(`
           SELECT 
               u.ava, 
               u.name, 
               mp.type, 
               mp.rating
           FROM users u
           LEFT JOIN master_profiles mp ON u.id = mp.user_id
           WHERE u.id = ?`,
           [id]
       );
       return rows[0];
    }
    static async getReviewsById(id) {
       const [rows] = await pool.query(`
        SELECT 
            a.id AS appointment_id,
            a.user_id,
            r.text AS text,
            r.rating AS rating,
            r.created_at AS created_at,
            u.ava,
            u.name
        FROM appointments a
        INNER JOIN reviews r ON a.id = r.appointment_id
        LEFT JOIN users u ON a.user_id = u.id
        WHERE a.master_id = ?`,
        [id]
       );
       return rows;
    }
    static async getServicesMaster(id) {
        const [rows] = await pool.query(
            `SELECT 
                u.*, 
                mp.type, 
                mp.rating
            FROM Users u
            LEFT JOIN master_service ms ON u.id = ms.master_id
            LEFT JOIN master_profiles mp ON u.id = mp.user_id
            WHERE ms.service_id = ? AND u.role = 'master'`,
            [id]
        );
        return rows;
    }

    static async updateAppointmentDate(id, data) {
        const { appointment_date, appointment_time } = data;
        await pool.query(
            'UPDATE Appointments SET appointment_date = ?, appointment_time = ? WHERE id = ?',
            [appointment_date, appointment_time, id]
        );
    }

    static async deleteAppointmentDate(id) {
        await pool.query(
            'UPDATE Appointments SET appointment_date = NULL WHERE id = ?',
            [id]
        );
    }

    // ======= Yslugi =======
 static async getAllCategory() {
    const [rows] = await pool.query('SELECT DISTINCT Category FROM Services');
    return rows
        .filter(row => row.Category !== null)
        .map(row => ({ name: row.Category }));
}
    static async getServiceMasters(serviceId) {
        const [rows] = await pool.query(
            'SELECT master_id FROM master_service WHERE service_id = ?',
            [serviceId]
        );
        return rows.map(row => row.master_id);
    }

    static async getServices(id) {
        const [rows] = await pool.query(
            `SELECT 
                ms.service_id, 
                s.name,
                CASE 
                    WHEN s.duration >= 60 AND s.duration % 60 = 0 THEN CONCAT(FLOOR(s.duration / 60), ' ч')
                    WHEN s.duration >= 60 THEN CONCAT(FLOOR(s.duration / 60), ' ч ', MOD(s.duration, 60), ' мин')
                    ELSE CONCAT(MOD(s.duration, 60), ' мин')
                END as duration
             FROM master_service ms
             JOIN Services s ON ms.service_id = s.id
             WHERE ms.master_id = ?`,
            [id]
        );
        return rows;
    }

    static async createService(name, description, duration, price, category, image_url = null) {
        const [result] = await pool.query(
            'INSERT INTO Services (name, description, duration, price, category, image_url) VALUES (?, ?, ?, ?, ?, ?)',
            [name, description, duration, price, category, image_url]
        );
        return result.insertId;
    }
    
    static async updateService(id, name, description, duration, price, category, image_url = null) {
        await pool.query(
            'UPDATE Services SET name = ?, description = ?, duration = ?, price = ?, category = ?, image_url = ? WHERE id = ?', 
            [name, description, duration, price, category, image_url, id]
        );
    }
    
    static async getServiceById(id) {
        const [rows] = await pool.query(`
            SELECT 
                id,
                name,
                description,
                price,
                category,
                image_url,
                CASE 
                    WHEN duration >= 60 AND duration % 60 = 0 THEN CONCAT(FLOOR(duration / 60), ' ч')
                    WHEN duration >= 60 THEN CONCAT(FLOOR(duration / 60), ' ч ', MOD(duration, 60), ' мин')
                    ELSE CONCAT(MOD(duration, 60), ' мин')
                END AS duration
            FROM Services 
            WHERE id = ?
        `, [id]);
        return rows[0];
    }
    
    static async deleteService(id) {
        await pool.query('DELETE FROM Services WHERE id = ?', [id]);
    }
    
    static async deleteServices(id) {
        await pool.query('DELETE FROM master_service WHERE service_id = ?', [id]);
    }
    
    static async createServices(data) {
        const { master_id, service_id } = data;   
        const [result] = await pool.query(
            'INSERT INTO master_service (master_id, service_id) VALUES (?, ?)',
            [master_id, service_id]
        );
        return result.insertId;
    }
    
    static async deleteServiceMasters(serviceId) {
      await pool.query('DELETE FROM master_service WHERE service_id = ?', [serviceId]);
    }
    // ======= Users =======
    static async getUserById(id) {
    const [rows] = await pool.query(`
        SELECT u.*, mp.type as specialty 
        FROM users u
        LEFT JOIN master_profiles mp ON u.id = mp.user_id
        WHERE u.id = ?
    `, [id]);
    return rows[0];
}

static async getAllUsers() {
    const [rows] = await pool.query(`
        SELECT 
            u.id, 
            u.email, 
            u.role, 
            u.registration_date,
            mp.type as specialty
        FROM users u
        LEFT JOIN master_profiles mp ON u.id = mp.user_id
        ORDER BY u.registration_date DESC
    `);
    return rows;
}

static async deletelUser(id) {
    await pool.query('DELETE FROM master_profiles WHERE user_id = ?', [id]);
    await pool.query('DELETE FROM users WHERE id = ?', [id]);
}

static async updateWithPassword(id, login, role, password) {
    const hashedPassword = await bcrypt.hash(password, 10);
    const [result] = await pool.query(
        'UPDATE users SET email = ?, role = ?, password = ? WHERE id = ?',
        [login, role, hashedPassword, id]
    );
    return result;
}

static async updateWithoutPassword(id, login, role) {
    const [result] = await pool.query(
        'UPDATE users SET email = ?, role = ? WHERE id = ?',
        [login, role, id]
    );
    return result;
}

static async addMasterProfile(userId, type) {
    const [result] = await pool.query(
        'INSERT INTO master_profiles (user_id, type) VALUES (?, ?)',
        [userId, type]
    );
    return result;
}

static async updateOrCreateMasterProfile(userId, type) {
    const [existing] = await pool.query(
        'SELECT user_id FROM master_profiles WHERE user_id = ?', 
        [userId]
    );
    
    if (existing.length > 0) {
        const [result] = await pool.query(
            'UPDATE master_profiles SET type = ? WHERE user_id = ?',
            [type, userId]
        );
        return result;
    } else {
        const [result] = await pool.query(
            'INSERT INTO master_profiles (user_id, type) VALUES (?, ?)',
            [userId, type]
        );
        return result;
    }
}

static async deleteMasterProfile(userId) {
    const [result] = await pool.query(
        'DELETE FROM master_profiles WHERE user_id = ?', 
        [userId]
    );
    return result;
}

    // ======= profile =======
    static async getProfile(id) {
    const [rows] = await pool.query('SELECT * FROM Users WHERE id = ?', [id]);
    return rows[0];
}

static async updateProfileWithPassword(id, ava, name, login, b_date, phone, password) {
    const hashedPassword = await bcrypt.hash(password, 10);
    const [result] = await pool.query(
        'UPDATE users SET ava = ?, name = ?, email = ?, b_date = ?, phone = ?, password = ? WHERE id = ?',
        [ava, name, login, b_date, phone, hashedPassword, id]
    );
    return result;
}

static async updateProfileWithoutPassword(id, ava, name, login, b_date, phone) {
    const [result] = await pool.query(
        'UPDATE users SET ava = ?, name = ?, email = ?, b_date = ?, phone = ? WHERE id = ?',
        [ava, name, login, b_date, phone, id]
    );
    return result;
}
}

module.exports = Item;