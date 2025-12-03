namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3170 = Foo of Foo3169 | Bar

[<RequireQualifiedAccess>]
module Foo3170 =
    let foo: Foo3170 = Foo3170.Foo Foo3169.foo
