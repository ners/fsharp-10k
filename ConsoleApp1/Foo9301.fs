namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9301 = Foo of Foo9300 | Bar

[<RequireQualifiedAccess>]
module Foo9301 =
    let foo: Foo9301 = Foo9301.Foo Foo9300.foo
