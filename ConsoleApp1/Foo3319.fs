namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3319 = Foo of Foo3318 | Bar

[<RequireQualifiedAccess>]
module Foo3319 =
    let foo: Foo3319 = Foo3319.Foo Foo3318.foo
