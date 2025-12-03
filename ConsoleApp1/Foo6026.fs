namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6026 = Foo of Foo6025 | Bar

[<RequireQualifiedAccess>]
module Foo6026 =
    let foo: Foo6026 = Foo6026.Foo Foo6025.foo
