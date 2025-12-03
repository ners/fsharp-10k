namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1594 = Foo of Foo1593 | Bar

[<RequireQualifiedAccess>]
module Foo1594 =
    let foo: Foo1594 = Foo1594.Foo Foo1593.foo
