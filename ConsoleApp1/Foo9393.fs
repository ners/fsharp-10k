namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9393 = Foo of Foo9392 | Bar

[<RequireQualifiedAccess>]
module Foo9393 =
    let foo: Foo9393 = Foo9393.Foo Foo9392.foo
