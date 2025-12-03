namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3685 = Foo of Foo3684 | Bar

[<RequireQualifiedAccess>]
module Foo3685 =
    let foo: Foo3685 = Foo3685.Foo Foo3684.foo
