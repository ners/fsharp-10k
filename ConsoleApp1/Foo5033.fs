namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5033 = Foo of Foo5032 | Bar

[<RequireQualifiedAccess>]
module Foo5033 =
    let foo: Foo5033 = Foo5033.Foo Foo5032.foo
