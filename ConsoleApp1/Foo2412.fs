namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2412 = Foo of Foo2411 | Bar

[<RequireQualifiedAccess>]
module Foo2412 =
    let foo: Foo2412 = Foo2412.Foo Foo2411.foo
