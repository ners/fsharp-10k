namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9302 = Foo of Foo9301 | Bar

[<RequireQualifiedAccess>]
module Foo9302 =
    let foo: Foo9302 = Foo9302.Foo Foo9301.foo
