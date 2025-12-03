namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2020 = Foo of Foo2019 | Bar

[<RequireQualifiedAccess>]
module Foo2020 =
    let foo: Foo2020 = Foo2020.Foo Foo2019.foo
