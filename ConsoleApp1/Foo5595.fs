namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5595 = Foo of Foo5594 | Bar

[<RequireQualifiedAccess>]
module Foo5595 =
    let foo: Foo5595 = Foo5595.Foo Foo5594.foo
