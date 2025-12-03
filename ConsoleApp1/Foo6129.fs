namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6129 = Foo of Foo6128 | Bar

[<RequireQualifiedAccess>]
module Foo6129 =
    let foo: Foo6129 = Foo6129.Foo Foo6128.foo
