namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5760 = Foo of Foo5759 | Bar

[<RequireQualifiedAccess>]
module Foo5760 =
    let foo: Foo5760 = Foo5760.Foo Foo5759.foo
