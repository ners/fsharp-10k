namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9306 = Foo of Foo9305 | Bar

[<RequireQualifiedAccess>]
module Foo9306 =
    let foo: Foo9306 = Foo9306.Foo Foo9305.foo
