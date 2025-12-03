namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5477 = Foo of Foo5476 | Bar

[<RequireQualifiedAccess>]
module Foo5477 =
    let foo: Foo5477 = Foo5477.Foo Foo5476.foo
