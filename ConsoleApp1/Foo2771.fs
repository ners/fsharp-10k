namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2771 = Foo of Foo2770 | Bar

[<RequireQualifiedAccess>]
module Foo2771 =
    let foo: Foo2771 = Foo2771.Foo Foo2770.foo
