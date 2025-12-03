namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1245 = Foo of Foo1244 | Bar

[<RequireQualifiedAccess>]
module Foo1245 =
    let foo: Foo1245 = Foo1245.Foo Foo1244.foo
