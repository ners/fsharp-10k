namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3169 = Foo of Foo3168 | Bar

[<RequireQualifiedAccess>]
module Foo3169 =
    let foo: Foo3169 = Foo3169.Foo Foo3168.foo
