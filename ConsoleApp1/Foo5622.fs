namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5622 = Foo of Foo5621 | Bar

[<RequireQualifiedAccess>]
module Foo5622 =
    let foo: Foo5622 = Foo5622.Foo Foo5621.foo
