namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6266 = Foo of Foo6265 | Bar

[<RequireQualifiedAccess>]
module Foo6266 =
    let foo: Foo6266 = Foo6266.Foo Foo6265.foo
