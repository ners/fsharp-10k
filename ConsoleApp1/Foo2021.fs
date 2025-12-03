namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2021 = Foo of Foo2020 | Bar

[<RequireQualifiedAccess>]
module Foo2021 =
    let foo: Foo2021 = Foo2021.Foo Foo2020.foo
