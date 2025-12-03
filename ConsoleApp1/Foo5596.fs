namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5596 = Foo of Foo5595 | Bar

[<RequireQualifiedAccess>]
module Foo5596 =
    let foo: Foo5596 = Foo5596.Foo Foo5595.foo
