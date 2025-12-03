namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo288 = Foo of Foo287 | Bar

[<RequireQualifiedAccess>]
module Foo288 =
    let foo: Foo288 = Foo288.Foo Foo287.foo
