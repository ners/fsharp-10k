namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2461 = Foo of Foo2460 | Bar

[<RequireQualifiedAccess>]
module Foo2461 =
    let foo: Foo2461 = Foo2461.Foo Foo2460.foo
