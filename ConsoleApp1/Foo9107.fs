namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9107 = Foo of Foo9106 | Bar

[<RequireQualifiedAccess>]
module Foo9107 =
    let foo: Foo9107 = Foo9107.Foo Foo9106.foo
