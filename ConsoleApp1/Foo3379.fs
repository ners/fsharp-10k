namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3379 = Foo of Foo3378 | Bar

[<RequireQualifiedAccess>]
module Foo3379 =
    let foo: Foo3379 = Foo3379.Foo Foo3378.foo
