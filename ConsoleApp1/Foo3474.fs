namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3474 = Foo of Foo3473 | Bar

[<RequireQualifiedAccess>]
module Foo3474 =
    let foo: Foo3474 = Foo3474.Foo Foo3473.foo
