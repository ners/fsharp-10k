namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9736 = Foo of Foo9735 | Bar

[<RequireQualifiedAccess>]
module Foo9736 =
    let foo: Foo9736 = Foo9736.Foo Foo9735.foo
