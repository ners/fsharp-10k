namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6202 = Foo of Foo6201 | Bar

[<RequireQualifiedAccess>]
module Foo6202 =
    let foo: Foo6202 = Foo6202.Foo Foo6201.foo
