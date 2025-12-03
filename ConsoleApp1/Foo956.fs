namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo956 = Foo of Foo955 | Bar

[<RequireQualifiedAccess>]
module Foo956 =
    let foo: Foo956 = Foo956.Foo Foo955.foo
