namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2049 = Foo of Foo2048 | Bar

[<RequireQualifiedAccess>]
module Foo2049 =
    let foo: Foo2049 = Foo2049.Foo Foo2048.foo
