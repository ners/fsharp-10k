namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2826 = Foo of Foo2825 | Bar

[<RequireQualifiedAccess>]
module Foo2826 =
    let foo: Foo2826 = Foo2826.Foo Foo2825.foo
