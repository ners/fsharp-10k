namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1242 = Foo of Foo1241 | Bar

[<RequireQualifiedAccess>]
module Foo1242 =
    let foo: Foo1242 = Foo1242.Foo Foo1241.foo
