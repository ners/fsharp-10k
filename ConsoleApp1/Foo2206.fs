namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2206 = Foo of Foo2205 | Bar

[<RequireQualifiedAccess>]
module Foo2206 =
    let foo: Foo2206 = Foo2206.Foo Foo2205.foo
