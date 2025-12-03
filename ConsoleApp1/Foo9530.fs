namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9530 = Foo of Foo9529 | Bar

[<RequireQualifiedAccess>]
module Foo9530 =
    let foo: Foo9530 = Foo9530.Foo Foo9529.foo
