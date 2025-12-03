namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo265 = Foo of Foo264 | Bar

[<RequireQualifiedAccess>]
module Foo265 =
    let foo: Foo265 = Foo265.Foo Foo264.foo
