namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9839 = Foo of Foo9838 | Bar

[<RequireQualifiedAccess>]
module Foo9839 =
    let foo: Foo9839 = Foo9839.Foo Foo9838.foo
