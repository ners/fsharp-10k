namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1063 = Foo of Foo1062 | Bar

[<RequireQualifiedAccess>]
module Foo1063 =
    let foo: Foo1063 = Foo1063.Foo Foo1062.foo
