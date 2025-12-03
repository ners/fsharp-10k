namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2504 = Foo of Foo2503 | Bar

[<RequireQualifiedAccess>]
module Foo2504 =
    let foo: Foo2504 = Foo2504.Foo Foo2503.foo
