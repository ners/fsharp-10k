namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1193 = Foo of Foo1192 | Bar

[<RequireQualifiedAccess>]
module Foo1193 =
    let foo: Foo1193 = Foo1193.Foo Foo1192.foo
