namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1175 = Foo of Foo1174 | Bar

[<RequireQualifiedAccess>]
module Foo1175 =
    let foo: Foo1175 = Foo1175.Foo Foo1174.foo
