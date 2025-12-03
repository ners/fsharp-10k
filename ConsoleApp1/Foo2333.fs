namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2333 = Foo of Foo2332 | Bar

[<RequireQualifiedAccess>]
module Foo2333 =
    let foo: Foo2333 = Foo2333.Foo Foo2332.foo
