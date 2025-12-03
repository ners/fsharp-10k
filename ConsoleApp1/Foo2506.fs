namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2506 = Foo of Foo2505 | Bar

[<RequireQualifiedAccess>]
module Foo2506 =
    let foo: Foo2506 = Foo2506.Foo Foo2505.foo
