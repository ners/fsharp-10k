namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2825 = Foo of Foo2824 | Bar

[<RequireQualifiedAccess>]
module Foo2825 =
    let foo: Foo2825 = Foo2825.Foo Foo2824.foo
