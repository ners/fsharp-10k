namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1055 = Foo of Foo1054 | Bar

[<RequireQualifiedAccess>]
module Foo1055 =
    let foo: Foo1055 = Foo1055.Foo Foo1054.foo
