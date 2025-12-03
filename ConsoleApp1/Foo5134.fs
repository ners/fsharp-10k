namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5134 = Foo of Foo5133 | Bar

[<RequireQualifiedAccess>]
module Foo5134 =
    let foo: Foo5134 = Foo5134.Foo Foo5133.foo
