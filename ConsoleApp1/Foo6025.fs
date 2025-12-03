namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6025 = Foo of Foo6024 | Bar

[<RequireQualifiedAccess>]
module Foo6025 =
    let foo: Foo6025 = Foo6025.Foo Foo6024.foo
