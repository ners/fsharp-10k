namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3171 = Foo of Foo3170 | Bar

[<RequireQualifiedAccess>]
module Foo3171 =
    let foo: Foo3171 = Foo3171.Foo Foo3170.foo
