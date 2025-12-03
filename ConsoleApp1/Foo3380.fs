namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3380 = Foo of Foo3379 | Bar

[<RequireQualifiedAccess>]
module Foo3380 =
    let foo: Foo3380 = Foo3380.Foo Foo3379.foo
