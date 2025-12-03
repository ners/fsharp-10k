namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6730 = Foo of Foo6729 | Bar

[<RequireQualifiedAccess>]
module Foo6730 =
    let foo: Foo6730 = Foo6730.Foo Foo6729.foo
