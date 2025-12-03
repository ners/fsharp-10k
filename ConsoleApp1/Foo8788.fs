namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8788 = Foo of Foo8787 | Bar

[<RequireQualifiedAccess>]
module Foo8788 =
    let foo: Foo8788 = Foo8788.Foo Foo8787.foo
