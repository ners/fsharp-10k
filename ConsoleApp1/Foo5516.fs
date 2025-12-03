namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5516 = Foo of Foo5515 | Bar

[<RequireQualifiedAccess>]
module Foo5516 =
    let foo: Foo5516 = Foo5516.Foo Foo5515.foo
