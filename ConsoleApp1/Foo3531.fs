namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3531 = Foo of Foo3530 | Bar

[<RequireQualifiedAccess>]
module Foo3531 =
    let foo: Foo3531 = Foo3531.Foo Foo3530.foo
