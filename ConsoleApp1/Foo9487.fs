namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9487 = Foo of Foo9486 | Bar

[<RequireQualifiedAccess>]
module Foo9487 =
    let foo: Foo9487 = Foo9487.Foo Foo9486.foo
