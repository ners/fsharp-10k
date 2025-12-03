namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6611 = Foo of Foo6610 | Bar

[<RequireQualifiedAccess>]
module Foo6611 =
    let foo: Foo6611 = Foo6611.Foo Foo6610.foo
