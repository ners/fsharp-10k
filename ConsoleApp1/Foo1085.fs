namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1085 = Foo of Foo1084 | Bar

[<RequireQualifiedAccess>]
module Foo1085 =
    let foo: Foo1085 = Foo1085.Foo Foo1084.foo
