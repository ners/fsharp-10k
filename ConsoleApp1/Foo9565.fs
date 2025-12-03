namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9565 = Foo of Foo9564 | Bar

[<RequireQualifiedAccess>]
module Foo9565 =
    let foo: Foo9565 = Foo9565.Foo Foo9564.foo
