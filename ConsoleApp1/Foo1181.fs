namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1181 = Foo of Foo1180 | Bar

[<RequireQualifiedAccess>]
module Foo1181 =
    let foo: Foo1181 = Foo1181.Foo Foo1180.foo
