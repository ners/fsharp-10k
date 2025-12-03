namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1122 = Foo of Foo1121 | Bar

[<RequireQualifiedAccess>]
module Foo1122 =
    let foo: Foo1122 = Foo1122.Foo Foo1121.foo
