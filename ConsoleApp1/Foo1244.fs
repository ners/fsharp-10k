namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1244 = Foo of Foo1243 | Bar

[<RequireQualifiedAccess>]
module Foo1244 =
    let foo: Foo1244 = Foo1244.Foo Foo1243.foo
