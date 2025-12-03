namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5523 = Foo of Foo5522 | Bar

[<RequireQualifiedAccess>]
module Foo5523 =
    let foo: Foo5523 = Foo5523.Foo Foo5522.foo
