namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1542 = Foo of Foo1541 | Bar

[<RequireQualifiedAccess>]
module Foo1542 =
    let foo: Foo1542 = Foo1542.Foo Foo1541.foo
