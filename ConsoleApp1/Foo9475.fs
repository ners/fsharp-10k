namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9475 = Foo of Foo9474 | Bar

[<RequireQualifiedAccess>]
module Foo9475 =
    let foo: Foo9475 = Foo9475.Foo Foo9474.foo
