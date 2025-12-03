namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6607 = Foo of Foo6606 | Bar

[<RequireQualifiedAccess>]
module Foo6607 =
    let foo: Foo6607 = Foo6607.Foo Foo6606.foo
