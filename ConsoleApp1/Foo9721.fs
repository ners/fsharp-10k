namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9721 = Foo of Foo9720 | Bar

[<RequireQualifiedAccess>]
module Foo9721 =
    let foo: Foo9721 = Foo9721.Foo Foo9720.foo
