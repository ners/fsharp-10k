namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1149 = Foo of Foo1148 | Bar

[<RequireQualifiedAccess>]
module Foo1149 =
    let foo: Foo1149 = Foo1149.Foo Foo1148.foo
