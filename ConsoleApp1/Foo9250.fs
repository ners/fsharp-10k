namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9250 = Foo of Foo9249 | Bar

[<RequireQualifiedAccess>]
module Foo9250 =
    let foo: Foo9250 = Foo9250.Foo Foo9249.foo
