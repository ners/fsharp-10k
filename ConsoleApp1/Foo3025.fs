namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3025 = Foo of Foo3024 | Bar

[<RequireQualifiedAccess>]
module Foo3025 =
    let foo: Foo3025 = Foo3025.Foo Foo3024.foo
