namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1343 = Foo of Foo1342 | Bar

[<RequireQualifiedAccess>]
module Foo1343 =
    let foo: Foo1343 = Foo1343.Foo Foo1342.foo
