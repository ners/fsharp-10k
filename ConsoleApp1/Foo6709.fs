namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6709 = Foo of Foo6708 | Bar

[<RequireQualifiedAccess>]
module Foo6709 =
    let foo: Foo6709 = Foo6709.Foo Foo6708.foo
