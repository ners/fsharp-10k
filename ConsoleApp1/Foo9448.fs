namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9448 = Foo of Foo9447 | Bar

[<RequireQualifiedAccess>]
module Foo9448 =
    let foo: Foo9448 = Foo9448.Foo Foo9447.foo
