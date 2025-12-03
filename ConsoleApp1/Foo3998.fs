namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3998 = Foo of Foo3997 | Bar

[<RequireQualifiedAccess>]
module Foo3998 =
    let foo: Foo3998 = Foo3998.Foo Foo3997.foo
