namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2251 = Foo of Foo2250 | Bar

[<RequireQualifiedAccess>]
module Foo2251 =
    let foo: Foo2251 = Foo2251.Foo Foo2250.foo
