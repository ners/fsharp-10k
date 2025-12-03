namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1567 = Foo of Foo1566 | Bar

[<RequireQualifiedAccess>]
module Foo1567 =
    let foo: Foo1567 = Foo1567.Foo Foo1566.foo
