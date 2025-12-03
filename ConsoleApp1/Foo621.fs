namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo621 = Foo of Foo620 | Bar

[<RequireQualifiedAccess>]
module Foo621 =
    let foo: Foo621 = Foo621.Foo Foo620.foo
