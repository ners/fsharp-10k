namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1123 = Foo of Foo1122 | Bar

[<RequireQualifiedAccess>]
module Foo1123 =
    let foo: Foo1123 = Foo1123.Foo Foo1122.foo
