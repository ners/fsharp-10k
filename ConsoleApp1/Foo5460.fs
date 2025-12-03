namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5460 = Foo of Foo5459 | Bar

[<RequireQualifiedAccess>]
module Foo5460 =
    let foo: Foo5460 = Foo5460.Foo Foo5459.foo
