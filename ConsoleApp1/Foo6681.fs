namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6681 = Foo of Foo6680 | Bar

[<RequireQualifiedAccess>]
module Foo6681 =
    let foo: Foo6681 = Foo6681.Foo Foo6680.foo
