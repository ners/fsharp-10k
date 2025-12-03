namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1603 = Foo of Foo1602 | Bar

[<RequireQualifiedAccess>]
module Foo1603 =
    let foo: Foo1603 = Foo1603.Foo Foo1602.foo
