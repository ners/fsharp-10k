namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5227 = Foo of Foo5226 | Bar

[<RequireQualifiedAccess>]
module Foo5227 =
    let foo: Foo5227 = Foo5227.Foo Foo5226.foo
