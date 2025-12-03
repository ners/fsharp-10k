namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo193 = Foo of Foo192 | Bar

[<RequireQualifiedAccess>]
module Foo193 =
    let foo: Foo193 = Foo193.Foo Foo192.foo
