namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6666 = Foo of Foo6665 | Bar

[<RequireQualifiedAccess>]
module Foo6666 =
    let foo: Foo6666 = Foo6666.Foo Foo6665.foo
