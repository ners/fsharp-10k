namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9559 = Foo of Foo9558 | Bar

[<RequireQualifiedAccess>]
module Foo9559 =
    let foo: Foo9559 = Foo9559.Foo Foo9558.foo
