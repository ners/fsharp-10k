namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6276 = Foo of Foo6275 | Bar

[<RequireQualifiedAccess>]
module Foo6276 =
    let foo: Foo6276 = Foo6276.Foo Foo6275.foo
