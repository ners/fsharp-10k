namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6024 = Foo of Foo6023 | Bar

[<RequireQualifiedAccess>]
module Foo6024 =
    let foo: Foo6024 = Foo6024.Foo Foo6023.foo
