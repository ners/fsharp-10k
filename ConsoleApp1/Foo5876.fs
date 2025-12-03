namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5876 = Foo of Foo5875 | Bar

[<RequireQualifiedAccess>]
module Foo5876 =
    let foo: Foo5876 = Foo5876.Foo Foo5875.foo
