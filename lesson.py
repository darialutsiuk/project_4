# def print_something(text):
#     print(f"Some{text}")
# def amount():
#     return 20
#
# print_something("Hello")
# print(amount())

# def recurtion(num):
#     print(num)
#     if num == 1:
#         return num
#     return recurtion(num - 1)
# recurtion(10)

# def fibonacci(number):
#     if number == 1:
#         return 1
#     if number == 2:
#         return 1
#     return fibonacci(number-1) + fibonacci(number-2)
# print(fibonacci(10))
#
# def factofial(number):
#     if number < 2:
#         return 1
#     return factofial(number - 1) * number
# print(factofial(998))



# age = int(input("Enter your age"))
# def check(age):
#     if age < 18 :
#         print("Ти можеш голосувати на виборах")
#     else:
#         print("Ти можеш голосувати на виборах")
# print()
#
# check(age)


# a = int(input("Enter your side"))
# b = int(input("Enter your side"))
# c = int(input("Enter your side"))
# if a == b == c:
#     print("Рівносторонній")
# elif a == b or b == c or c == b:
#     print("Рівнобедрений")
# else:
#     print("Різносторонній")



# list = []
# for i in range(5):
#     test = input("")
#     list.append(test)
# name = list[0]
# for i in list:
#     if len(name) < len(i):
#         name = i
#
# print(name)


account = {
    "number": "4561-8846-4686-4566",
    "balance": 0

}
def deposite(account:dict,amount):
    account["balance"] += amount
def getCach(account, amount):
    if account["balance"] < amount:
        print(f'Your balance {account["balance"]} You can't get {amount}')
        return None
    account["balance"] -= amount
    return amount

deposite(account, 200)
deposite(account, 200)
deposite(account, 200)
print(account)
result = getCach(account, 100)
print(result)
print(account)