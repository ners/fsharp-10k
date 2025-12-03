namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5199 = Foo of Foo5198 | Bar

[<RequireQualifiedAccess>]
module Foo5199 =
    let foo: Foo5199 = Foo5199.Foo Foo5198.foo
