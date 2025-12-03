namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1189 = Foo of Foo1188 | Bar

[<RequireQualifiedAccess>]
module Foo1189 =
    let foo: Foo1189 = Foo1189.Foo Foo1188.foo
