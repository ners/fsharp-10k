namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6099 = Foo of Foo6098 | Bar

[<RequireQualifiedAccess>]
module Foo6099 =
    let foo: Foo6099 = Foo6099.Foo Foo6098.foo
