namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9595 = Foo of Foo9594 | Bar

[<RequireQualifiedAccess>]
module Foo9595 =
    let foo: Foo9595 = Foo9595.Foo Foo9594.foo
