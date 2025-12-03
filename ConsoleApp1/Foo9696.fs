namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9696 = Foo of Foo9695 | Bar

[<RequireQualifiedAccess>]
module Foo9696 =
    let foo: Foo9696 = Foo9696.Foo Foo9695.foo
