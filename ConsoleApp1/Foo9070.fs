namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9070 = Foo of Foo9069 | Bar

[<RequireQualifiedAccess>]
module Foo9070 =
    let foo: Foo9070 = Foo9070.Foo Foo9069.foo
