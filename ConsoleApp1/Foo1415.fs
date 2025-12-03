namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1415 = Foo of Foo1414 | Bar

[<RequireQualifiedAccess>]
module Foo1415 =
    let foo: Foo1415 = Foo1415.Foo Foo1414.foo
