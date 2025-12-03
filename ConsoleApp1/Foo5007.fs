namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5007 = Foo of Foo5006 | Bar

[<RequireQualifiedAccess>]
module Foo5007 =
    let foo: Foo5007 = Foo5007.Foo Foo5006.foo
