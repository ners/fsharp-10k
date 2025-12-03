namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo503 = Foo of Foo502 | Bar

[<RequireQualifiedAccess>]
module Foo503 =
    let foo: Foo503 = Foo503.Foo Foo502.foo
