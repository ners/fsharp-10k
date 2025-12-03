namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1114 = Foo of Foo1113 | Bar

[<RequireQualifiedAccess>]
module Foo1114 =
    let foo: Foo1114 = Foo1114.Foo Foo1113.foo
