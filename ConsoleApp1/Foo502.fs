namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo502 = Foo of Foo501 | Bar

[<RequireQualifiedAccess>]
module Foo502 =
    let foo: Foo502 = Foo502.Foo Foo501.foo
