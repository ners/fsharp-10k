namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6665 = Foo of Foo6664 | Bar

[<RequireQualifiedAccess>]
module Foo6665 =
    let foo: Foo6665 = Foo6665.Foo Foo6664.foo
