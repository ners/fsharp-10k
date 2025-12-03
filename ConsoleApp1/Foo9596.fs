namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9596 = Foo of Foo9595 | Bar

[<RequireQualifiedAccess>]
module Foo9596 =
    let foo: Foo9596 = Foo9596.Foo Foo9595.foo
