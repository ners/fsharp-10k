namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6961 = Foo of Foo6960 | Bar

[<RequireQualifiedAccess>]
module Foo6961 =
    let foo: Foo6961 = Foo6961.Foo Foo6960.foo
