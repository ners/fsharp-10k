namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo712 = Foo of Foo711 | Bar

[<RequireQualifiedAccess>]
module Foo712 =
    let foo: Foo712 = Foo712.Foo Foo711.foo
