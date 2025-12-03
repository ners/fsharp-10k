namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo957 = Foo of Foo956 | Bar

[<RequireQualifiedAccess>]
module Foo957 =
    let foo: Foo957 = Foo957.Foo Foo956.foo
