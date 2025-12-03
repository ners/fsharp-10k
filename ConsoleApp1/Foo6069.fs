namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6069 = Foo of Foo6068 | Bar

[<RequireQualifiedAccess>]
module Foo6069 =
    let foo: Foo6069 = Foo6069.Foo Foo6068.foo
