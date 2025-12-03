namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6171 = Foo of Foo6170 | Bar

[<RequireQualifiedAccess>]
module Foo6171 =
    let foo: Foo6171 = Foo6171.Foo Foo6170.foo
