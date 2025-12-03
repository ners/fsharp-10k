namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2402 = Foo of Foo2401 | Bar

[<RequireQualifiedAccess>]
module Foo2402 =
    let foo: Foo2402 = Foo2402.Foo Foo2401.foo
