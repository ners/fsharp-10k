namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6176 = Foo of Foo6175 | Bar

[<RequireQualifiedAccess>]
module Foo6176 =
    let foo: Foo6176 = Foo6176.Foo Foo6175.foo
