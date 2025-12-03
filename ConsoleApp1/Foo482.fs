namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo482 = Foo of Foo481 | Bar

[<RequireQualifiedAccess>]
module Foo482 =
    let foo: Foo482 = Foo482.Foo Foo481.foo
