namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9491 = Foo of Foo9490 | Bar

[<RequireQualifiedAccess>]
module Foo9491 =
    let foo: Foo9491 = Foo9491.Foo Foo9490.foo
