namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5532 = Foo of Foo5531 | Bar

[<RequireQualifiedAccess>]
module Foo5532 =
    let foo: Foo5532 = Foo5532.Foo Foo5531.foo
