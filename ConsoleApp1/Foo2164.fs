namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2164 = Foo of Foo2163 | Bar

[<RequireQualifiedAccess>]
module Foo2164 =
    let foo: Foo2164 = Foo2164.Foo Foo2163.foo
