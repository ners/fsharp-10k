namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9983 = Foo of Foo9982 | Bar

[<RequireQualifiedAccess>]
module Foo9983 =
    let foo: Foo9983 = Foo9983.Foo Foo9982.foo
