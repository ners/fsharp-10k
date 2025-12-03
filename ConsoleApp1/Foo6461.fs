namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6461 = Foo of Foo6460 | Bar

[<RequireQualifiedAccess>]
module Foo6461 =
    let foo: Foo6461 = Foo6461.Foo Foo6460.foo
