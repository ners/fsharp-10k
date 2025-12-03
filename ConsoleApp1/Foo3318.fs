namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3318 = Foo of Foo3317 | Bar

[<RequireQualifiedAccess>]
module Foo3318 =
    let foo: Foo3318 = Foo3318.Foo Foo3317.foo
