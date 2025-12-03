namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6312 = Foo of Foo6311 | Bar

[<RequireQualifiedAccess>]
module Foo6312 =
    let foo: Foo6312 = Foo6312.Foo Foo6311.foo
