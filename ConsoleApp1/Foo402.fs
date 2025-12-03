namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo402 = Foo of Foo401 | Bar

[<RequireQualifiedAccess>]
module Foo402 =
    let foo: Foo402 = Foo402.Foo Foo401.foo
