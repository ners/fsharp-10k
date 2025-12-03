namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6391 = Foo of Foo6390 | Bar

[<RequireQualifiedAccess>]
module Foo6391 =
    let foo: Foo6391 = Foo6391.Foo Foo6390.foo
