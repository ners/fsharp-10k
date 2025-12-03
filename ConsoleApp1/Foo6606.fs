namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6606 = Foo of Foo6605 | Bar

[<RequireQualifiedAccess>]
module Foo6606 =
    let foo: Foo6606 = Foo6606.Foo Foo6605.foo
