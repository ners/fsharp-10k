namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9145 = Foo of Foo9144 | Bar

[<RequireQualifiedAccess>]
module Foo9145 =
    let foo: Foo9145 = Foo9145.Foo Foo9144.foo
