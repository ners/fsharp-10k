namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3708 = Foo of Foo3707 | Bar

[<RequireQualifiedAccess>]
module Foo3708 =
    let foo: Foo3708 = Foo3708.Foo Foo3707.foo
