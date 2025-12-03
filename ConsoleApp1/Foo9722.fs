namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9722 = Foo of Foo9721 | Bar

[<RequireQualifiedAccess>]
module Foo9722 =
    let foo: Foo9722 = Foo9722.Foo Foo9721.foo
