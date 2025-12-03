namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3696 = Foo of Foo3695 | Bar

[<RequireQualifiedAccess>]
module Foo3696 =
    let foo: Foo3696 = Foo3696.Foo Foo3695.foo
