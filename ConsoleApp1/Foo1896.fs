namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1896 = Foo of Foo1895 | Bar

[<RequireQualifiedAccess>]
module Foo1896 =
    let foo: Foo1896 = Foo1896.Foo Foo1895.foo
