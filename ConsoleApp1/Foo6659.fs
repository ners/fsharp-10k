namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6659 = Foo of Foo6658 | Bar

[<RequireQualifiedAccess>]
module Foo6659 =
    let foo: Foo6659 = Foo6659.Foo Foo6658.foo
