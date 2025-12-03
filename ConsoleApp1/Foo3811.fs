namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3811 = Foo of Foo3810 | Bar

[<RequireQualifiedAccess>]
module Foo3811 =
    let foo: Foo3811 = Foo3811.Foo Foo3810.foo
