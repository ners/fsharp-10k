namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2452 = Foo of Foo2451 | Bar

[<RequireQualifiedAccess>]
module Foo2452 =
    let foo: Foo2452 = Foo2452.Foo Foo2451.foo
