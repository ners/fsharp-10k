namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6663 = Foo of Foo6662 | Bar

[<RequireQualifiedAccess>]
module Foo6663 =
    let foo: Foo6663 = Foo6663.Foo Foo6662.foo
