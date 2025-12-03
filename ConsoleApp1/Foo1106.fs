namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1106 = Foo of Foo1105 | Bar

[<RequireQualifiedAccess>]
module Foo1106 =
    let foo: Foo1106 = Foo1106.Foo Foo1105.foo
