namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9307 = Foo of Foo9306 | Bar

[<RequireQualifiedAccess>]
module Foo9307 =
    let foo: Foo9307 = Foo9307.Foo Foo9306.foo
