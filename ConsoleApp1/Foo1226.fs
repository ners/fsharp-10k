namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1226 = Foo of Foo1225 | Bar

[<RequireQualifiedAccess>]
module Foo1226 =
    let foo: Foo1226 = Foo1226.Foo Foo1225.foo
