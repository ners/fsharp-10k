namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2770 = Foo of Foo2769 | Bar

[<RequireQualifiedAccess>]
module Foo2770 =
    let foo: Foo2770 = Foo2770.Foo Foo2769.foo
