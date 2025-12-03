namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6790 = Foo of Foo6789 | Bar

[<RequireQualifiedAccess>]
module Foo6790 =
    let foo: Foo6790 = Foo6790.Foo Foo6789.foo
