namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1448 = Foo of Foo1447 | Bar

[<RequireQualifiedAccess>]
module Foo1448 =
    let foo: Foo1448 = Foo1448.Foo Foo1447.foo
