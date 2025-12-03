namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4373 = Foo of Foo4372 | Bar

[<RequireQualifiedAccess>]
module Foo4373 =
    let foo: Foo4373 = Foo4373.Foo Foo4372.foo
