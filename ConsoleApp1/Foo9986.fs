namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9986 = Foo of Foo9985 | Bar

[<RequireQualifiedAccess>]
module Foo9986 =
    let foo: Foo9986 = Foo9986.Foo Foo9985.foo
