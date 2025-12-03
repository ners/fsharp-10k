namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5555 = Foo of Foo5554 | Bar

[<RequireQualifiedAccess>]
module Foo5555 =
    let foo: Foo5555 = Foo5555.Foo Foo5554.foo
