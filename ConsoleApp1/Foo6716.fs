namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6716 = Foo of Foo6715 | Bar

[<RequireQualifiedAccess>]
module Foo6716 =
    let foo: Foo6716 = Foo6716.Foo Foo6715.foo
