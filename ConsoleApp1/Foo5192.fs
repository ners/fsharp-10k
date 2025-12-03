namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5192 = Foo of Foo5191 | Bar

[<RequireQualifiedAccess>]
module Foo5192 =
    let foo: Foo5192 = Foo5192.Foo Foo5191.foo
