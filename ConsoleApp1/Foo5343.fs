namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5343 = Foo of Foo5342 | Bar

[<RequireQualifiedAccess>]
module Foo5343 =
    let foo: Foo5343 = Foo5343.Foo Foo5342.foo
