namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9570 = Foo of Foo9569 | Bar

[<RequireQualifiedAccess>]
module Foo9570 =
    let foo: Foo9570 = Foo9570.Foo Foo9569.foo
