namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1593 = Foo of Foo1592 | Bar

[<RequireQualifiedAccess>]
module Foo1593 =
    let foo: Foo1593 = Foo1593.Foo Foo1592.foo
