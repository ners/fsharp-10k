namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1526 = Foo of Foo1525 | Bar

[<RequireQualifiedAccess>]
module Foo1526 =
    let foo: Foo1526 = Foo1526.Foo Foo1525.foo
