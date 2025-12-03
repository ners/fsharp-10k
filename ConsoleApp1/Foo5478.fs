namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5478 = Foo of Foo5477 | Bar

[<RequireQualifiedAccess>]
module Foo5478 =
    let foo: Foo5478 = Foo5478.Foo Foo5477.foo
