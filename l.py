password = "ds0jjo"

password2 = "1dDsojjo"

# def checkPassword(password):
#     if len(password ) < 8 :
#         return False
#     for i in password:
#         if i.isupper():
#             return True
#         if i.isdigit():
#             return False
#     return True
#
#
# print(checkPassword(password2))



# def check_password(password):
#     valid = False
#     for letter in password:
#         if letter.isupper():
#             valid = True
#         if letter.isdigit():
#             valid = True
#
#     if valid and len(password) >= 8:
#         return True
#     return False
#
# print(check_password(password2))

def check_password(password: str):
    valid = False
    for letter in password:
        if letter.isupper():
            valid = True
        if letter.isdigit():
            valid = True
        if letter == "@":
            pass
    if valid and len(password) >= 8:
        return True
    return False

print(check_password(password2))

users = [{"login":"test", "password":"Test123"},
         {"login":"test2", "password":"Lord2"},
         {"login":"test3", "password":"Bingo1"},
         {"login":"test4", "password":"Bingo1asa"}]

login = input("enter login")

for user in users:
    if user["login"] == login:
        while True:
            password = input("Please enter password ")
            if user["password"] == password:
                print("Good")
            else:
                print("Try again")
print("Please register")
while True:
    password = input(f"Enter password for user:{login} ")
    if check_password(password):
        user = {
        "login":login,
        "password":password
        }
        users.append((user))
    break

print(users)