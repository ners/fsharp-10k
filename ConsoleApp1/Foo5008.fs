namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5008 = Foo of Foo5007 | Bar

[<RequireQualifiedAccess>]
module Foo5008 =
    let foo: Foo5008 = Foo5008.Foo Foo5007.foo
