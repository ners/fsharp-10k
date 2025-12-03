namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2467 = Foo of Foo2466 | Bar

[<RequireQualifiedAccess>]
module Foo2467 =
    let foo: Foo2467 = Foo2467.Foo Foo2466.foo
