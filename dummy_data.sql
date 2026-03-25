USE GreenLifeDB;

-- Insert Customers
INSERT IGNORE INTO Customer (Id, Username, Password, Name, Email, Phone, Address) VALUES 
(100, 'john@example.com', 'pass123', 'John Smith', 'john@example.com', '123-456-7890', '123 Meadow Lane'),
(101, 'jane@example.com', 'pass456', 'Jane Doe', 'jane@example.com', '987-654-3210', '456 Orchard Blvd'),
(102, 'mike@example.com', 'pass789', 'Mike Johnson', 'mike@example.com', '555-012-3456', '789 Pinecrest Dr'),
(103, 'sarah@example.com', 'passabc', 'Sarah Wilson', 'sarah@example.com', '555-987-6543', '321 Oak Ridge');

-- Insert Products
INSERT IGNORE INTO Product (ProductID, Name, Category, Price, Stock, Supplier, Discount) VALUES 
-- Fruits
(100, 'Organic Fuji Apples (1lb)', 'Fruits', 3.99, 150, 'Green Valley Farms', 0.0),
(107, 'Organic Bananas (Bunch)', 'Fruits', 2.49, 100, 'Tropical Harvest', 0.0),
(108, 'Sweet Strawberries (16oz)', 'Fruits', 4.99, 45, 'Berry Lane', 10.0),
(109, 'Hass Avocados (3pk)', 'Fruits', 5.50, 60, 'Sun-Kissed Groceries', 0.0),
-- Vegetables
(101, 'Fresh Carrots (Bunch)', 'Vegetables', 1.49, 200, 'Root Organics', 0.0),
(105, 'Kale Leaves (Bundle)', 'Vegetables', 2.00, 15, 'Green Valley Farms', 0.0),
(110, 'Organic Spinach (5oz)', 'Vegetables', 3.25, 30, 'Green Valley Farms', 0.0),
(111, 'Red Bell Peppers (2pk)', 'Vegetables', 3.99, 80, 'Green Valley Farms', 5.0),
-- Dairy
(102, 'Almond Milk (Unsweetened)', 'Dairy', 4.99, 50, 'Nutty Delights', 5.0),
(104, 'Free Range Eggs (Dozen)', 'Dairy', 5.20, 30, 'Happy Hens', 0.0),
(112, 'Organic Whole Milk (1/2gal)', 'Dairy', 4.75, 25, 'Midwest Dairy', 0.0),
(113, 'Greek Yogurt (32oz)', 'Dairy', 6.50, 20, 'Midwest Dairy', 0.0),
-- Snacks
(103, 'Organic Quinoa (1kg)', 'Snacks', 8.50, 80, 'Grain Masters', 0.0),
(114, 'Mixed Nuts (12oz)', 'Snacks', 12.99, 15, 'Nutty Delights', 15.0),
(115, 'Rice Crackers (Baked)', 'Snacks', 3.25, 40, 'Asian Delights', 0.0),
-- Pantry
(106, 'Organic Honey (500g)', 'Pantry', 9.99, 4, 'Bee Happy', 10.0),
(116, 'Olive Oil (Extra Virgin)', 'Pantry', 14.50, 12, 'Medita Organics', 0.0),
(117, 'Dark Chocolate (85%)', 'Pantry', 3.99, 50, 'ChocoPure', 5.0);

-- Insert Orders
INSERT IGNORE INTO Orders (OrderID, CustomerID, OrderDate, Status, TotalAmount) VALUES 
(100, 100, '2026-03-10 10:30:00', 'Delivered', 13.18),
(101, 101, '2026-03-22 14:45:00', 'Pending', 13.24),
(102, 100, '2026-03-24 09:15:00', 'Shipped', 22.45),
(103, 102, '2026-03-25 08:30:00', 'Pending', 34.12);

-- Insert OrderItems
INSERT IGNORE INTO OrderItems (OrderItemID, OrderID, ProductID, Quantity, Price) VALUES 
(100, 100, 100, 2, 3.99),
(101, 100, 104, 1, 5.20),
(102, 101, 103, 1, 8.50),
(103, 101, 102, 1, 4.74),
(104, 102, 110, 2, 3.25),
(105, 102, 111, 1, 3.79), -- discounted price
(106, 103, 116, 1, 14.50),
(107, 103, 114, 1, 11.04); -- discounted price

-- Insert Reviews
INSERT IGNORE INTO Review (ReviewID, ProductID, CustomerID, Rating, Comment) VALUES 
(100, 100, 100, 5, 'Absolutely delicious and incredibly fresh! Highly recommend.'),
(101, 104, 100, 4, 'Great eggs, the yolks are very orange and tasty.'),
(102, 103, 101, 5, 'High quality organic quinoa, cooks perfectly fluffy every time.'),
(103, 102, 101, 4, 'Tastes good but wish the bottle was glass.'),
(104, 108, 102, 5, 'Best strawberries ever!'),
(105, 116, 102, 5, 'Very premium olive oil, smells amazing.');
