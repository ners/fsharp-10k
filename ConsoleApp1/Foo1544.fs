namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1544 = Foo of Foo1543 | Bar

[<RequireQualifiedAccess>]
module Foo1544 =
    let foo: Foo1544 = Foo1544.Foo Foo1543.foo
