using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ExpressTicketCinemaSystem.Src.Cinema.Api.Example.Partner
{
    public class CreateScreenExampleFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var controllerName = context.ApiDescription.ActionDescriptor.RouteValues["controller"];
            var actionName = context.ApiDescription.ActionDescriptor.RouteValues["action"];

            if (controllerName != "Partners" || actionName != "CreateScreen")
            {
                return;
            }

            // Request Body Example
            if (operation.RequestBody != null)
            {
                operation.RequestBody.Description = "Create screen request";
                var content = operation.RequestBody.Content.FirstOrDefault(c => c.Key == "application/json").Value;
                if (content != null)
                {
                    content.Examples.Clear();
                    content.Examples.Add("Create Screen", new OpenApiExample
                    {
                        Value = new OpenApiString(
                        """
                        {
                          "screenName": "Phòng 4 - Premium",
                          "code": "LOTTE_HL_P4",
                          "description": "Phòng chiếu cao cấp với ghế da massage",
                          "screenType": "premium",
                          "soundSystem": "Dolby Atmos",
                          "capacity": 80,
                          "seatRows": 8,
                          "seatColumns": 10
                        }
                        """
                        )
                    });
                }
            }

            // Parameters examples
            var cinemaIdParam = operation.Parameters.FirstOrDefault(p => p.Name == "cinema_id");
            if (cinemaIdParam != null)
            {
                cinemaIdParam.Description = "Cinema ID";
                cinemaIdParam.Examples = new Dictionary<string, OpenApiExample>
                {
                    ["Example"] = new OpenApiExample { Value = new OpenApiString("4") }
                };
            }

            // Response 200 OK
            if (operation.Responses.ContainsKey("200"))
            {
                var response = operation.Responses["200"];
                var content = response.Content.FirstOrDefault(c => c.Key == "application/json").Value;
                if (content != null)
                {
                    content.Examples.Clear();
                    content.Examples.Add("Success", new OpenApiExample
                    {
                        Value = new OpenApiString(
                        """
                        {
                          "message": "Tạo phòng thành công",
                          "result": {
                            "screenId": 10,
                            "cinemaId": 4,
                            "cinemaName": "Lotte Hòa Lạc",
                            "screenName": "Phòng 4 - Premium",
                            "code": "LOTTE_HL_P4",
                            "description": "Phòng chiếu cao cấp với ghế da massage",
                            "screenType": "premium",
                            "soundSystem": "Dolby Atmos",
                            "capacity": 80,
                            "seatRows": 8,
                            "seatColumns": 10,
                            "isActive": true,
                            "hasSeatLayout": false,
                            "createdDate": "2024-01-25T14:30:00Z",
                            "updatedDate": "2024-01-25T14:30:00Z"
                          }
                        }
                        """
                        )
                    });
                }
            }

            // Response 400 Bad Request
            if (operation.Responses.ContainsKey("400"))
            {
                var response = operation.Responses["400"];
                var content = response.Content.FirstOrDefault(c => c.Key == "application/json").Value;
                if (content != null)
                {
                    content.Examples.Clear();
                    content.Examples.Add("Validation Error", new OpenApiExample
                    {
                        Value = new OpenApiString(
                        """
                        {
                          "message": "Lỗi xác thực dữ liệu",
                          "errors": {
                            "screenName": {
                              "msg": "Tên phòng là bắt buộc",
                              "path": "screenName"
                            },
                            "code": {
                              "msg": "Mã phòng chỉ được chứa chữ cái, số và dấu gạch dưới",
                              "path": "code"
                            },
                            "capacity": {
                              "msg": "Sức chứa phải lớn hơn 0",
                              "path": "capacity"
                            }
                          }
                        }
                        """
                        )
                    });
                }
            }

            // Response 401 Unauthorized
            if (operation.Responses.ContainsKey("401"))
            {
                var response = operation.Responses["401"];
                var content = response.Content.FirstOrDefault(c => c.Key == "application/json").Value;
                if (content != null)
                {
                    content.Examples.Clear();
                    content.Examples.Add("Unauthorized", new OpenApiExample
                    {
                        Value = new OpenApiString(
                        """
                        {
                          "message": "Xác thực thất bại",
                          "errors": {
                            "contract": {
                              "msg": "Partner chưa có hợp đồng active hoặc hợp đồng đã hết hạn",
                              "path": "contract",
                              "location": "authorization"
                            }
                          }
                        }
                        """
                        )
                    });
                }
            }

            // Response 404 Not Found
            if (operation.Responses.ContainsKey("404"))
            {
                var response = operation.Responses["404"];
                var content = response.Content.FirstOrDefault(c => c.Key == "application/json").Value;
                if (content != null)
                {
                    content.Examples.Clear();
                    content.Examples.Add("Not Found", new OpenApiExample
                    {
                        Value = new OpenApiString(
                        """
                        {
                          "message": "Không tìm thấy rạp với ID này hoặc không thuộc quyền quản lý của bạn"
                        }
                        """
                        )
                    });
                }
            }

            // Response 409 Conflict
            if (operation.Responses.ContainsKey("409"))
            {
                var response = operation.Responses["409"];
                var content = response.Content.FirstOrDefault(c => c.Key == "application/json").Value;
                if (content != null)
                {
                    content.Examples.Clear();
                    content.Examples.Add("Conflict", new OpenApiExample
                    {
                        Value = new OpenApiString(
                        """
                        {
                          "message": "Dữ liệu bị xung đột",
                          "errors": {
                            "code": {
                              "msg": "Mã phòng đã tồn tại trong rạp này",
                              "path": "code"
                            }
                          }
                        }
                        """
                        )
                    });
                }
            }

            // Response 500 Internal Server Error
            if (operation.Responses.ContainsKey("500"))
            {
                var response = operation.Responses["500"];
                var content = response.Content.FirstOrDefault(c => c.Key == "application/json").Value;
                if (content != null)
                {
                    content.Examples.Clear();
                    content.Examples.Add("Server Error", new OpenApiExample
                    {
                        Value = new OpenApiString(
                        """
                        {
                          "message": "Đã xảy ra lỗi hệ thống khi tạo phòng."
                        }
                        """
                        )
                    });
                }
            }
        }
    }
}