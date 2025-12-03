namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9141 = Foo of Foo9140 | Bar

[<RequireQualifiedAccess>]
module Foo9141 =
    let foo: Foo9141 = Foo9141.Foo Foo9140.foo
