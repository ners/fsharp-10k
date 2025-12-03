namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9545 = Foo of Foo9544 | Bar

[<RequireQualifiedAccess>]
module Foo9545 =
    let foo: Foo9545 = Foo9545.Foo Foo9544.foo
