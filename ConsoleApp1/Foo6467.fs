namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6467 = Foo of Foo6466 | Bar

[<RequireQualifiedAccess>]
module Foo6467 =
    let foo: Foo6467 = Foo6467.Foo Foo6466.foo
