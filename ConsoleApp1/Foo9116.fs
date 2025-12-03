namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9116 = Foo of Foo9115 | Bar

[<RequireQualifiedAccess>]
module Foo9116 =
    let foo: Foo9116 = Foo9116.Foo Foo9115.foo
