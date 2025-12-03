namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5996 = Foo of Foo5995 | Bar

[<RequireQualifiedAccess>]
module Foo5996 =
    let foo: Foo5996 = Foo5996.Foo Foo5995.foo
