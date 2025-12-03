namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2768 = Foo of Foo2767 | Bar

[<RequireQualifiedAccess>]
module Foo2768 =
    let foo: Foo2768 = Foo2768.Foo Foo2767.foo
