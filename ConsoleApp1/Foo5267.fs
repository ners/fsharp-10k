namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5267 = Foo of Foo5266 | Bar

[<RequireQualifiedAccess>]
module Foo5267 =
    let foo: Foo5267 = Foo5267.Foo Foo5266.foo
