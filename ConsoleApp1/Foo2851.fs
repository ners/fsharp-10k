namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2851 = Foo of Foo2850 | Bar

[<RequireQualifiedAccess>]
module Foo2851 =
    let foo: Foo2851 = Foo2851.Foo Foo2850.foo
