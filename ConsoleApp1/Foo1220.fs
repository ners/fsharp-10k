namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1220 = Foo of Foo1219 | Bar

[<RequireQualifiedAccess>]
module Foo1220 =
    let foo: Foo1220 = Foo1220.Foo Foo1219.foo
