namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9486 = Foo of Foo9485 | Bar

[<RequireQualifiedAccess>]
module Foo9486 =
    let foo: Foo9486 = Foo9486.Foo Foo9485.foo
