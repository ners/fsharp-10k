namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9984 = Foo of Foo9983 | Bar

[<RequireQualifiedAccess>]
module Foo9984 =
    let foo: Foo9984 = Foo9984.Foo Foo9983.foo
