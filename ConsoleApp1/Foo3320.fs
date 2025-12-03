namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3320 = Foo of Foo3319 | Bar

[<RequireQualifiedAccess>]
module Foo3320 =
    let foo: Foo3320 = Foo3320.Foo Foo3319.foo
