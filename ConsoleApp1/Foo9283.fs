namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9283 = Foo of Foo9282 | Bar

[<RequireQualifiedAccess>]
module Foo9283 =
    let foo: Foo9283 = Foo9283.Foo Foo9282.foo
