namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9242 = Foo of Foo9241 | Bar

[<RequireQualifiedAccess>]
module Foo9242 =
    let foo: Foo9242 = Foo9242.Foo Foo9241.foo
