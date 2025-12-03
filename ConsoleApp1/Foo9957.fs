namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9957 = Foo of Foo9956 | Bar

[<RequireQualifiedAccess>]
module Foo9957 =
    let foo: Foo9957 = Foo9957.Foo Foo9956.foo
