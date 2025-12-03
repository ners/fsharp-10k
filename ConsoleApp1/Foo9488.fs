namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9488 = Foo of Foo9487 | Bar

[<RequireQualifiedAccess>]
module Foo9488 =
    let foo: Foo9488 = Foo9488.Foo Foo9487.foo
