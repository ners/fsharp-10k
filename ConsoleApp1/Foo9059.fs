namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9059 = Foo of Foo9058 | Bar

[<RequireQualifiedAccess>]
module Foo9059 =
    let foo: Foo9059 = Foo9059.Foo Foo9058.foo
