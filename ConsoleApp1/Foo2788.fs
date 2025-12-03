namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2788 = Foo of Foo2787 | Bar

[<RequireQualifiedAccess>]
module Foo2788 =
    let foo: Foo2788 = Foo2788.Foo Foo2787.foo
