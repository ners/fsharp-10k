namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2515 = Foo of Foo2514 | Bar

[<RequireQualifiedAccess>]
module Foo2515 =
    let foo: Foo2515 = Foo2515.Foo Foo2514.foo
