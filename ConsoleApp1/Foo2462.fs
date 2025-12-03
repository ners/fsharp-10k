namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2462 = Foo of Foo2461 | Bar

[<RequireQualifiedAccess>]
module Foo2462 =
    let foo: Foo2462 = Foo2462.Foo Foo2461.foo
