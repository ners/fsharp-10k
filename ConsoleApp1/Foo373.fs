namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo373 = Foo of Foo372 | Bar

[<RequireQualifiedAccess>]
module Foo373 =
    let foo: Foo373 = Foo373.Foo Foo372.foo
