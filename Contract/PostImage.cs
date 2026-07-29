using System;
using System.Collections.Generic;
using System.Text;

namespace Contract;

public record GetPostImageDto(int Id, string ImageUrl);
public record UploadImageResponseDto(string ImageUrl);