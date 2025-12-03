namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9902 = Foo of Foo9901 | Bar

[<RequireQualifiedAccess>]
module Foo9902 =
    let foo: Foo9902 = Foo9902.Foo Foo9901.foo
