namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6501 = Foo of Foo6500 | Bar

[<RequireQualifiedAccess>]
module Foo6501 =
    let foo: Foo6501 = Foo6501.Foo Foo6500.foo
