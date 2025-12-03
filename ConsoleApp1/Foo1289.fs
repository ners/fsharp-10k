namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1289 = Foo of Foo1288 | Bar

[<RequireQualifiedAccess>]
module Foo1289 =
    let foo: Foo1289 = Foo1289.Foo Foo1288.foo
