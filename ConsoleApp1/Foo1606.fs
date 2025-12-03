namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1606 = Foo of Foo1605 | Bar

[<RequireQualifiedAccess>]
module Foo1606 =
    let foo: Foo1606 = Foo1606.Foo Foo1605.foo
