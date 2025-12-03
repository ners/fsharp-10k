namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo622 = Foo of Foo621 | Bar

[<RequireQualifiedAccess>]
module Foo622 =
    let foo: Foo622 = Foo622.Foo Foo621.foo
