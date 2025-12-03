namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1560 = Foo of Foo1559 | Bar

[<RequireQualifiedAccess>]
module Foo1560 =
    let foo: Foo1560 = Foo1560.Foo Foo1559.foo
