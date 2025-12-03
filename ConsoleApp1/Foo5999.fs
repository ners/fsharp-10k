namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5999 = Foo of Foo5998 | Bar

[<RequireQualifiedAccess>]
module Foo5999 =
    let foo: Foo5999 = Foo5999.Foo Foo5998.foo
