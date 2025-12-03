namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9483 = Foo of Foo9482 | Bar

[<RequireQualifiedAccess>]
module Foo9483 =
    let foo: Foo9483 = Foo9483.Foo Foo9482.foo
