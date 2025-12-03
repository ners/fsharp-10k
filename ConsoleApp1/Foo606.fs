namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo606 = Foo of Foo605 | Bar

[<RequireQualifiedAccess>]
module Foo606 =
    let foo: Foo606 = Foo606.Foo Foo605.foo
