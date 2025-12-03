namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo274 = Foo of Foo273 | Bar

[<RequireQualifiedAccess>]
module Foo274 =
    let foo: Foo274 = Foo274.Foo Foo273.foo
