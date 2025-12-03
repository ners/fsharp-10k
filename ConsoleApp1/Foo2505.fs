namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2505 = Foo of Foo2504 | Bar

[<RequireQualifiedAccess>]
module Foo2505 =
    let foo: Foo2505 = Foo2505.Foo Foo2504.foo
