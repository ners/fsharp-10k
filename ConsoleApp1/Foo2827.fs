namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2827 = Foo of Foo2826 | Bar

[<RequireQualifiedAccess>]
module Foo2827 =
    let foo: Foo2827 = Foo2827.Foo Foo2826.foo
