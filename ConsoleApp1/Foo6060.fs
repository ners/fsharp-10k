namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6060 = Foo of Foo6059 | Bar

[<RequireQualifiedAccess>]
module Foo6060 =
    let foo: Foo6060 = Foo6060.Foo Foo6059.foo
