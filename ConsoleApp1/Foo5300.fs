namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5300 = Foo of Foo5299 | Bar

[<RequireQualifiedAccess>]
module Foo5300 =
    let foo: Foo5300 = Foo5300.Foo Foo5299.foo
