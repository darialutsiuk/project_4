import sys
import time

import pygame

import random

pygame.init()

screen = pygame.display.set_mode((600, 400))
FONT = pygame.font.Font(None, 50)

x = random.randint(0, 600 - 50)
y = random.randint(0, 400 - 50)

rect_color = (0, 255, 110)
#rect = pygame.Rect(x, y, 50, 50)

mouse_x = 0
mouse_y = 0

rect_count_click = 0

start_time = time.time()
clock = pygame.time.Clock()
print(clock)
while True:

    for event in pygame.event.get():
        if event.type == pygame.QUIT:
            pygame.quit()
            sys.exit()
        if event.type == pygame.KEYDOWN:
            if event.key == pygame.K_UP:
                y -= 10
            if event.key == pygame.K_DOWN:
                y += 10
            if event.key == pygame.K_LEFT:
                x -= 10
            if event.key == pygame.K_RIGHT:
                x += 10

        if event.type == pygame.MOUSEBUTTONDOWN:
            red = random.randint(0, 255)
            blue = random.randint(0, 255)
            green = random.randint(0, 255)
            rect_color = (red, green, blue)

            mouse_x, mouse_y = event.pos
            #mouse_y = event.pos
            print(f'position {event.pos}')
            print(f'X {mouse_x}')
            print(f'Y {mouse_y}')
            if x <= mouse_x <= x + 50 and y <= mouse_y + 50:
                x = random.randint(0, 600 - 50)
                y = random.randint(0, 400 - 50)
                rect_count_click +=1
                start_time = time.time()

    elapsed_time = round((time.time() - start_time, 2))
           # print(f'X = {mouse_x}')
            #print(f'Y = {mouse_y}')


    screen.fill((0, 0, 0))

    text = FONT.render(f'Click {rect_count_click} times', True, (255, 110, 50 ))
    screen.blit(text, (235, 0))

    elapsed_time = round(time.time() - start_time, 2)
    text = FONT.render(f'Time {elapsed_time} sec', True, (255, 110, 50))
    screen.blit(text, (10, 10))


    rect = pygame.Rect(x, y, 50, 50)
    pygame.draw.rect(screen, rect_color, rect, 0 )

    if rect_count_click < 10 and elapsed_time > 6:
        screen.fill((0, 0, 0))
        text = FONT.render(f'"Gameover", True,  (255, 110, 50))
        text2 = FONT.render(f'"You get {rect_count_click}", True,  (255, 110, 50))
        screen.bilt(text, (235, 170))

    pygame.display.flip()


     clock.tick(60)
