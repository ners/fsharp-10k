namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1161 = Foo of Foo1160 | Bar

[<RequireQualifiedAccess>]
module Foo1161 =
    let foo: Foo1161 = Foo1161.Foo Foo1160.foo
