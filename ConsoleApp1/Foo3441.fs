namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3441 = Foo of Foo3440 | Bar

[<RequireQualifiedAccess>]
module Foo3441 =
    let foo: Foo3441 = Foo3441.Foo Foo3440.foo
