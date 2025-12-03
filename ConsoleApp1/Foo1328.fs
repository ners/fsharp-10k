namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1328 = Foo of Foo1327 | Bar

[<RequireQualifiedAccess>]
module Foo1328 =
    let foo: Foo1328 = Foo1328.Foo Foo1327.foo
