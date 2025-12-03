namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5634 = Foo of Foo5633 | Bar

[<RequireQualifiedAccess>]
module Foo5634 =
    let foo: Foo5634 = Foo5634.Foo Foo5633.foo
