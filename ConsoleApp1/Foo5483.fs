namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5483 = Foo of Foo5482 | Bar

[<RequireQualifiedAccess>]
module Foo5483 =
    let foo: Foo5483 = Foo5483.Foo Foo5482.foo
