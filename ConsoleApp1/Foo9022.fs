namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9022 = Foo of Foo9021 | Bar

[<RequireQualifiedAccess>]
module Foo9022 =
    let foo: Foo9022 = Foo9022.Foo Foo9021.foo
