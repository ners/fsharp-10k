namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3313 = Foo of Foo3312 | Bar

[<RequireQualifiedAccess>]
module Foo3313 =
    let foo: Foo3313 = Foo3313.Foo Foo3312.foo
