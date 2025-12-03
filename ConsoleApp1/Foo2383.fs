namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2383 = Foo of Foo2382 | Bar

[<RequireQualifiedAccess>]
module Foo2383 =
    let foo: Foo2383 = Foo2383.Foo Foo2382.foo
