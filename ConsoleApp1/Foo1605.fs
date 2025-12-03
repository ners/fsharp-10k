namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1605 = Foo of Foo1604 | Bar

[<RequireQualifiedAccess>]
module Foo1605 =
    let foo: Foo1605 = Foo1605.Foo Foo1604.foo
