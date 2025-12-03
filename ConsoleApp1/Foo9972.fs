namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9972 = Foo of Foo9971 | Bar

[<RequireQualifiedAccess>]
module Foo9972 =
    let foo: Foo9972 = Foo9972.Foo Foo9971.foo
