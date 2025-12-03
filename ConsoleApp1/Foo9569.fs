namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9569 = Foo of Foo9568 | Bar

[<RequireQualifiedAccess>]
module Foo9569 =
    let foo: Foo9569 = Foo9569.Foo Foo9568.foo
