namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1021 = Foo of Foo1020 | Bar

[<RequireQualifiedAccess>]
module Foo1021 =
    let foo: Foo1021 = Foo1021.Foo Foo1020.foo
