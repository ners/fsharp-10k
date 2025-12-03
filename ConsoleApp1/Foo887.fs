namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo887 = Foo of Foo886 | Bar

[<RequireQualifiedAccess>]
module Foo887 =
    let foo: Foo887 = Foo887.Foo Foo886.foo
