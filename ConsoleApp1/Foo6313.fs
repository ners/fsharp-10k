namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6313 = Foo of Foo6312 | Bar

[<RequireQualifiedAccess>]
module Foo6313 =
    let foo: Foo6313 = Foo6313.Foo Foo6312.foo
