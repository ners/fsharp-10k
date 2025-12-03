namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5985 = Foo of Foo5984 | Bar

[<RequireQualifiedAccess>]
module Foo5985 =
    let foo: Foo5985 = Foo5985.Foo Foo5984.foo
