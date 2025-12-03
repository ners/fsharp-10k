namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6495 = Foo of Foo6494 | Bar

[<RequireQualifiedAccess>]
module Foo6495 =
    let foo: Foo6495 = Foo6495.Foo Foo6494.foo
