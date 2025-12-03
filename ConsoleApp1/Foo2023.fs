namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2023 = Foo of Foo2022 | Bar

[<RequireQualifiedAccess>]
module Foo2023 =
    let foo: Foo2023 = Foo2023.Foo Foo2022.foo
