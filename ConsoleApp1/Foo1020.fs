namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1020 = Foo of Foo1019 | Bar

[<RequireQualifiedAccess>]
module Foo1020 =
    let foo: Foo1020 = Foo1020.Foo Foo1019.foo
