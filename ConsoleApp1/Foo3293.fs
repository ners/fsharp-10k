namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3293 = Foo of Foo3292 | Bar

[<RequireQualifiedAccess>]
module Foo3293 =
    let foo: Foo3293 = Foo3293.Foo Foo3292.foo
