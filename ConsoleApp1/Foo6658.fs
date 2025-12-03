namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6658 = Foo of Foo6657 | Bar

[<RequireQualifiedAccess>]
module Foo6658 =
    let foo: Foo6658 = Foo6658.Foo Foo6657.foo
