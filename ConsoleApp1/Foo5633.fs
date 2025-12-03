namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5633 = Foo of Foo5632 | Bar

[<RequireQualifiedAccess>]
module Foo5633 =
    let foo: Foo5633 = Foo5633.Foo Foo5632.foo
