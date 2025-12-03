namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2722 = Foo of Foo2721 | Bar

[<RequireQualifiedAccess>]
module Foo2722 =
    let foo: Foo2722 = Foo2722.Foo Foo2721.foo
