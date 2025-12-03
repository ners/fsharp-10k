namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1513 = Foo of Foo1512 | Bar

[<RequireQualifiedAccess>]
module Foo1513 =
    let foo: Foo1513 = Foo1513.Foo Foo1512.foo
