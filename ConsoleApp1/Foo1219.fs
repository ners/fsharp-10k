namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1219 = Foo of Foo1218 | Bar

[<RequireQualifiedAccess>]
module Foo1219 =
    let foo: Foo1219 = Foo1219.Foo Foo1218.foo
