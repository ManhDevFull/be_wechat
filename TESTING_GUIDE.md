# Hướng dẫn Test API /auth/register

## Yêu cầu trước khi test

### 1. Database đã được setup
Đảm bảo đã chạy migration scripts:
```bash
psql -h localhost -p 5433 -U manh -d postgres -f /home/manhdev/Student/Project/TrangBong/DB/user.sql
psql -h localhost -p 5433 -U manh -d postgres -f /home/manhdev/Student/Project/TrangBong/DB/auth.sql
```

### 2. UserService PHẢI chạy trước
**QUAN TRỌNG:** AuthService gọi gRPC đến UserService, nên UserService phải chạy trước!

```bash
# Terminal 1: Chạy UserService
cd /home/manhdev/Student/Project/TrangBong/BE
dotnet run --project UserService
```

Đợi đến khi thấy log:
```
Now listening on: http://localhost:5002
```

### 3. Sau đó mới chạy AuthService
```bash
# Terminal 2: Chạy AuthService
cd /home/manhdev/Student/Project/TrangBong/BE
dotnet run --project AuthService
```

Đợi đến khi thấy log:
```
Now listening on: http://localhost:5001
```

---

## Cách test trên Swagger

### Bước 1: Mở Swagger UI
Truy cập: http://localhost:5001/swagger

### Bước 2: Tìm endpoint POST /auth/register
Click vào endpoint để mở ra

### Bước 3: Click "Try it out"

### Bước 4: Nhập dữ liệu test
**QUAN TRỌNG:** Đừng dùng giá trị mặc định `"string"`, phải nhập giá trị thực:

```json
{
  "name": "Nguyen Van A",
  "phone": "0901234567",
  "password": "MyPassword123"
}
```

### Bước 5: Click "Execute"

### Kết quả mong đợi:
**Response Code:** 200 OK

**Response Body:**
```json
{
  "userId": "uuid-string-here",
  "next": "/complete-profile"
}
```

---

## Test với curl (alternative)

```bash
curl -X POST http://localhost:5001/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Nguyen Van A",
    "phone": "0901234567",
    "password": "MyPassword123"
  }'
```

---

## Test duplicate phone (should fail)

Chạy lại request với cùng phone number:

```json
{
  "name": "Tran Thi B",
  "phone": "0901234567",
  "password": "AnotherPassword"
}
```

**Expected Response:** 400 Bad Request
```
PHONE_EXISTS
```

---

## Verify trong Database

```bash
psql -h localhost -p 5433 -U manh -d user_service \
  -c "SELECT _id, name, email, phone, created_at FROM users;"
```

Bạn sẽ thấy user mới được tạo với:
- `_id`: UUID
- `name`: "Nguyen Van A"
- `email`: "0901234567" (tạm thời = phone)
- `phone`: "0901234567"
- `created_at`: timestamp

---

## Troubleshooting

### Lỗi: "Error connecting to subchannel"
**Nguyên nhân:** UserService chưa chạy hoặc chạy sai port

**Giải pháp:**
1. Kiểm tra UserService đang chạy: `http://localhost:5002`
2. Restart AuthService sau khi UserService đã chạy

### Lỗi: Database connection failed
**Nguyên nhân:** PostgreSQL chưa chạy hoặc database chưa được tạo

**Giải pháp:**
```bash
# Kiểm tra PostgreSQL
pg_isready -h localhost -p 5433

# Tạo lại databases nếu cần
psql -h localhost -p 5433 -U manh -d postgres -f /home/manhdev/Student/Project/TrangBong/DB/user.sql
```

### Lỗi: 400 Bad Request với "PHONE_EXISTS"
**Nguyên nhân:** Phone number đã tồn tại trong database

**Giải pháp:** Đổi sang phone number khác hoặc xóa user cũ:
```bash
psql -h localhost -p 5433 -U manh -d user_service \
  -c "DELETE FROM users WHERE phone = '0901234567';"
```
