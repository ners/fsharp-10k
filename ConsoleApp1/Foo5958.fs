namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5958 = Foo of Foo5957 | Bar

[<RequireQualifiedAccess>]
module Foo5958 =
    let foo: Foo5958 = Foo5958.Foo Foo5957.foo
