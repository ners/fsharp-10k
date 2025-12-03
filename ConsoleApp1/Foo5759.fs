namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5759 = Foo of Foo5758 | Bar

[<RequireQualifiedAccess>]
module Foo5759 =
    let foo: Foo5759 = Foo5759.Foo Foo5758.foo
