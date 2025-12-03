namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6392 = Foo of Foo6391 | Bar

[<RequireQualifiedAccess>]
module Foo6392 =
    let foo: Foo6392 = Foo6392.Foo Foo6391.foo
