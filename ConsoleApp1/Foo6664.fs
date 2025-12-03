namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6664 = Foo of Foo6663 | Bar

[<RequireQualifiedAccess>]
module Foo6664 =
    let foo: Foo6664 = Foo6664.Foo Foo6663.foo
