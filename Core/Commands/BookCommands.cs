using Core.Authorization;
using Core.DTOs;
using Core.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Commands;
public record AddBookCommand(UserClaims User, AddBookDTO input) : IRequest<Book>;
public record AddBookPageCommand(UserClaims User, AddBookPageDTO input) : IRequest<BookPage>;
public record UpdateBookCommand(UserClaims User, UpdateBookDTO input) : IRequest<Book>;