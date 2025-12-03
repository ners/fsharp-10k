namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9985 = Foo of Foo9984 | Bar

[<RequireQualifiedAccess>]
module Foo9985 =
    let foo: Foo9985 = Foo9985.Foo Foo9984.foo
