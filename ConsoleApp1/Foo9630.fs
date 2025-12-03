namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9630 = Foo of Foo9629 | Bar

[<RequireQualifiedAccess>]
module Foo9630 =
    let foo: Foo9630 = Foo9630.Foo Foo9629.foo
