namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9476 = Foo of Foo9475 | Bar

[<RequireQualifiedAccess>]
module Foo9476 =
    let foo: Foo9476 = Foo9476.Foo Foo9475.foo
