namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3908 = Foo of Foo3907 | Bar

[<RequireQualifiedAccess>]
module Foo3908 =
    let foo: Foo3908 = Foo3908.Foo Foo3907.foo
