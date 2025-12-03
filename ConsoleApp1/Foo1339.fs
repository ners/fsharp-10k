namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1339 = Foo of Foo1338 | Bar

[<RequireQualifiedAccess>]
module Foo1339 =
    let foo: Foo1339 = Foo1339.Foo Foo1338.foo
