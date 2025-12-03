namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3440 = Foo of Foo3439 | Bar

[<RequireQualifiedAccess>]
module Foo3440 =
    let foo: Foo3440 = Foo3440.Foo Foo3439.foo
