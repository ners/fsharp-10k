namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6194 = Foo of Foo6193 | Bar

[<RequireQualifiedAccess>]
module Foo6194 =
    let foo: Foo6194 = Foo6194.Foo Foo6193.foo
