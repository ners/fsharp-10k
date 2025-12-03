namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3265 = Foo of Foo3264 | Bar

[<RequireQualifiedAccess>]
module Foo3265 =
    let foo: Foo3265 = Foo3265.Foo Foo3264.foo
