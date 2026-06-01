# Contributing to UserManagementAPI

Thank you for your interest in contributing to UserManagementAPI! This document provides guidelines and instructions for contributing.

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git
- A code editor (Visual Studio 2026, VS Code, or JetBrains Rider)

### First-Time Setup

1. **Fork and Clone**
   ```bash
   git clone https://github.com/yourusername/UserManagementAPI.git
   cd UserManagementAPI
   ```

2. **Configure Authentication**
   ```bash
   cd UserManagementAPI
   cp appsettings.example.json appsettings.Development.json
   ```

   Edit `appsettings.Development.json` and add your development tokens:
   ```json
   {
	 "Authentication": {
	   "ValidTokens": ["your-local-dev-token"]
	 }
   }
   ```

3. **Build and Run**
   ```bash
   dotnet build
   dotnet run
   ```

4. **Verify Setup**
   ```powershell
   # Test health endpoint (no auth)
   Invoke-RestMethod -Uri "http://localhost:5140/api/health"

   # Test authenticated endpoint
   $headers = @{'Authorization' = 'Bearer your-local-dev-token'}
   Invoke-RestMethod -Uri "http://localhost:5140/api/users" -Headers $headers
   ```

## 📝 Contribution Guidelines

### Code Style

- Follow standard C# coding conventions
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Keep methods focused and single-purpose
- Write self-documenting code with minimal comments

### Branching Strategy

- `main` - Production-ready code
- `develop` - Integration branch for features
- Feature branches: `feature/your-feature-name`
- Bug fixes: `bugfix/issue-description`
- Hot fixes: `hotfix/critical-issue`

### Making Changes

1. **Create a Branch**
   ```bash
   git checkout -b feature/your-feature-name
   ```

2. **Make Your Changes**
   - Write clean, maintainable code
   - Follow existing patterns and architecture
   - Add tests for new functionality
   - Update documentation as needed

3. **Test Your Changes**
   ```bash
   dotnet build
   dotnet test
   ```

4. **Commit Your Changes**
   ```bash
   git add .
   git commit -m "feat: add new feature description"
   ```

   Follow [Conventional Commits](https://www.conventionalcommits.org/):
   - `feat:` - New feature
   - `fix:` - Bug fix
   - `docs:` - Documentation changes
   - `style:` - Code style changes (formatting, etc.)
   - `refactor:` - Code refactoring
   - `test:` - Adding or updating tests
   - `chore:` - Maintenance tasks

5. **Push and Create PR**
   ```bash
   git push origin feature/your-feature-name
   ```

   Then create a Pull Request on GitHub.

## 🧪 Testing

### Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Writing Tests

- Add unit tests for new business logic
- Add integration tests for API endpoints
- Ensure tests are isolated and repeatable
- Use meaningful test names that describe the scenario

Example:
```csharp
[Fact]
public async Task CreateUser_WithValidData_ReturnsCreatedResult()
{
	// Arrange
	var dto = new CreateUserDto { /* ... */ };

	// Act
	var result = await _controller.CreateUser(dto);

	// Assert
	var createdResult = Assert.IsType<CreatedAtActionResult>(result);
	// ...
}
```

## 📋 Pull Request Process

1. **Ensure PR Quality**
   - All tests pass
   - Code builds without warnings
   - Documentation is updated
   - No merge conflicts with target branch

2. **PR Description**
   - Clearly describe what changes were made
   - Reference any related issues (#123)
   - Include screenshots for UI changes
   - List any breaking changes

3. **Code Review**
   - Address reviewer feedback promptly
   - Keep discussions focused and professional
   - Be open to suggestions and improvements

4. **Merging**
   - PRs require at least one approval
   - Squash commits for cleaner history
   - Delete branch after merging

## 🐛 Reporting Bugs

### Before Reporting

- Check if the issue already exists
- Verify it's reproducible on the latest version
- Collect relevant error messages and logs

### Bug Report Template

```markdown
**Describe the bug**
A clear description of what the bug is.

**To Reproduce**
Steps to reproduce the behavior:
1. Call endpoint '...'
2. With payload '...'
3. See error

**Expected behavior**
What you expected to happen.

**Actual behavior**
What actually happened.

**Environment**
- OS: [e.g., Windows 11]
- .NET Version: [e.g., 10.0]
- Browser: [if applicable]

**Additional context**
Any other context, logs, or screenshots.
```

## 💡 Suggesting Features

We welcome feature suggestions! Please:

1. **Check Existing Issues** - Your idea may already be proposed
2. **Create an Issue** - Use the feature request template
3. **Provide Context** - Explain the use case and value
4. **Be Specific** - Include examples and mockups if applicable

### Feature Request Template

```markdown
**Problem Statement**
What problem does this feature solve?

**Proposed Solution**
How should this feature work?

**Alternatives Considered**
What other solutions did you consider?

**Additional Context**
Any mockups, examples, or references.
```

## 🏗️ Architecture Guidelines

### Project Structure

- **Controllers** - API endpoints and request/response handling
- **DTOs** - Data Transfer Objects for request/response payloads
- **Models** - Domain entities
- **Repositories** - Data access layer
- **Middleware** - Cross-cutting concerns (auth, logging, errors)
- **Data** - Database context and configurations

### Design Principles

- **Separation of Concerns** - Keep layers independent
- **Dependency Injection** - Use DI for loose coupling
- **Repository Pattern** - Abstract data access
- **DTO Pattern** - Separate API contracts from domain models
- **Middleware Pipeline** - Order matters (exceptions → auth → logging)

### Adding New Features

When adding features:

1. **Create DTOs** if accepting/returning new data
2. **Update Models** if domain changes are needed
3. **Extend Repository** for new data operations
4. **Add Controller Actions** for new endpoints
5. **Update OpenAPI** documentation (automatic via attributes)
6. **Add Tests** for new functionality
7. **Update README** with new capabilities

## 🔒 Security

- **Never commit secrets** (tokens, passwords, connection strings)
- **Use `appsettings.Development.json`** for local secrets (gitignored)
- **Report security issues privately** - See [SECURITY.md](SECURITY.md)
- **Validate all inputs** - Never trust user data
- **Follow OWASP guidelines** - Top 10 and API Security

## 📚 Resources

### Learning

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core/)
- [EF Core Documentation](https://docs.microsoft.com/ef/core/)
- [REST API Best Practices](https://restfulapi.net/)

### Tools

- [Postman](https://www.postman.com/) - API testing
- [Swagger/Scalar](http://localhost:5140/scalar/v1) - Interactive API docs
- [SonarLint](https://www.sonarlint.org/) - Code quality in IDE

## ✅ Checklist

Before submitting a PR, ensure:

- [ ] Code builds successfully
- [ ] All tests pass
- [ ] New features have tests
- [ ] Documentation is updated
- [ ] No sensitive data in commits
- [ ] Commit messages follow conventions
- [ ] Code follows project style
- [ ] PR description is complete

## 🤝 Code of Conduct

### Our Pledge

We are committed to providing a welcoming and inclusive experience for everyone.

### Expected Behavior

- Be respectful and professional
- Accept constructive criticism gracefully
- Focus on what's best for the project
- Show empathy toward other contributors

### Unacceptable Behavior

- Harassment, discrimination, or offensive comments
- Trolling or insulting remarks
- Spam or self-promotion
- Any conduct that would be inappropriate in a professional setting

## 📞 Getting Help

- **Questions?** Open a GitHub Discussion
- **Bugs?** Open an Issue with the bug template
- **Features?** Open an Issue with the feature template
- **Security?** See [SECURITY.md](SECURITY.md)

## 📄 License

By contributing, you agree that your contributions will be licensed under the same license as the project (MIT License).

---

Thank you for contributing to UserManagementAPI! 🎉
