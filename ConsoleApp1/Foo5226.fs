namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5226 = Foo of Foo5225 | Bar

[<RequireQualifiedAccess>]
module Foo5226 =
    let foo: Foo5226 = Foo5226.Foo Foo5225.foo
