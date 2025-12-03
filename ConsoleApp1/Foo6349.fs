namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6349 = Foo of Foo6348 | Bar

[<RequireQualifiedAccess>]
module Foo6349 =
    let foo: Foo6349 = Foo6349.Foo Foo6348.foo
