namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6023 = Foo of Foo6022 | Bar

[<RequireQualifiedAccess>]
module Foo6023 =
    let foo: Foo6023 = Foo6023.Foo Foo6022.foo
