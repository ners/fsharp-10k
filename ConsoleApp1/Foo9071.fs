namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9071 = Foo of Foo9070 | Bar

[<RequireQualifiedAccess>]
module Foo9071 =
    let foo: Foo9071 = Foo9071.Foo Foo9070.foo
