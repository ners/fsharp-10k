namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2721 = Foo of Foo2720 | Bar

[<RequireQualifiedAccess>]
module Foo2721 =
    let foo: Foo2721 = Foo2721.Foo Foo2720.foo
