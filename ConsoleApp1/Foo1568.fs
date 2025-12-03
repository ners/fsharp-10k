namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1568 = Foo of Foo1567 | Bar

[<RequireQualifiedAccess>]
module Foo1568 =
    let foo: Foo1568 = Foo1568.Foo Foo1567.foo
