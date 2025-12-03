namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3276 = Foo of Foo3275 | Bar

[<RequireQualifiedAccess>]
module Foo3276 =
    let foo: Foo3276 = Foo3276.Foo Foo3275.foo
