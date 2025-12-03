namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1514 = Foo of Foo1513 | Bar

[<RequireQualifiedAccess>]
module Foo1514 =
    let foo: Foo1514 = Foo1514.Foo Foo1513.foo
