namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8637 = Foo of Foo8636 | Bar

[<RequireQualifiedAccess>]
module Foo8637 =
    let foo: Foo8637 = Foo8637.Foo Foo8636.foo
