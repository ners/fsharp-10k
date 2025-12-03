namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9447 = Foo of Foo9446 | Bar

[<RequireQualifiedAccess>]
module Foo9447 =
    let foo: Foo9447 = Foo9447.Foo Foo9446.foo
