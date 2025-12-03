namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5431 = Foo of Foo5430 | Bar

[<RequireQualifiedAccess>]
module Foo5431 =
    let foo: Foo5431 = Foo5431.Foo Foo5430.foo
