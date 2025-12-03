namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2767 = Foo of Foo2766 | Bar

[<RequireQualifiedAccess>]
module Foo2767 =
    let foo: Foo2767 = Foo2767.Foo Foo2766.foo
