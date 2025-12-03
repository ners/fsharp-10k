namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1105 = Foo of Foo1104 | Bar

[<RequireQualifiedAccess>]
module Foo1105 =
    let foo: Foo1105 = Foo1105.Foo Foo1104.foo
