namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3812 = Foo of Foo3811 | Bar

[<RequireQualifiedAccess>]
module Foo3812 =
    let foo: Foo3812 = Foo3812.Foo Foo3811.foo
