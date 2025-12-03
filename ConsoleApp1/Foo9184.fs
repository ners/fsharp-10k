namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9184 = Foo of Foo9183 | Bar

[<RequireQualifiedAccess>]
module Foo9184 =
    let foo: Foo9184 = Foo9184.Foo Foo9183.foo
