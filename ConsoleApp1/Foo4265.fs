namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4265 = Foo of Foo4264 | Bar

[<RequireQualifiedAccess>]
module Foo4265 =
    let foo: Foo4265 = Foo4265.Foo Foo4264.foo
