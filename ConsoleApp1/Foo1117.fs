namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1117 = Foo of Foo1116 | Bar

[<RequireQualifiedAccess>]
module Foo1117 =
    let foo: Foo1117 = Foo1117.Foo Foo1116.foo
