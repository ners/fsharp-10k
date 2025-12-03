namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9288 = Foo of Foo9287 | Bar

[<RequireQualifiedAccess>]
module Foo9288 =
    let foo: Foo9288 = Foo9288.Foo Foo9287.foo
