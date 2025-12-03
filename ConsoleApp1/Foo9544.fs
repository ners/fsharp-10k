namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9544 = Foo of Foo9543 | Bar

[<RequireQualifiedAccess>]
module Foo9544 =
    let foo: Foo9544 = Foo9544.Foo Foo9543.foo
