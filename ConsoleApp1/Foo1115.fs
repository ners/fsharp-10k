namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1115 = Foo of Foo1114 | Bar

[<RequireQualifiedAccess>]
module Foo1115 =
    let foo: Foo1115 = Foo1115.Foo Foo1114.foo
