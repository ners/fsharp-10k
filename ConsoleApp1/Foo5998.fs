namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5998 = Foo of Foo5997 | Bar

[<RequireQualifiedAccess>]
module Foo5998 =
    let foo: Foo5998 = Foo5998.Foo Foo5997.foo
