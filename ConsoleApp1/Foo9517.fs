namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9517 = Foo of Foo9516 | Bar

[<RequireQualifiedAccess>]
module Foo9517 =
    let foo: Foo9517 = Foo9517.Foo Foo9516.foo
