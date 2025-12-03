namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo217 = Foo of Foo216 | Bar

[<RequireQualifiedAccess>]
module Foo217 =
    let foo: Foo217 = Foo217.Foo Foo216.foo
