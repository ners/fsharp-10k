namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9586 = Foo of Foo9585 | Bar

[<RequireQualifiedAccess>]
module Foo9586 =
    let foo: Foo9586 = Foo9586.Foo Foo9585.foo
