namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5155 = Foo of Foo5154 | Bar

[<RequireQualifiedAccess>]
module Foo5155 =
    let foo: Foo5155 = Foo5155.Foo Foo5154.foo
