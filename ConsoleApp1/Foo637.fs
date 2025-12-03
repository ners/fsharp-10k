namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo637 = Foo of Foo636 | Bar

[<RequireQualifiedAccess>]
module Foo637 =
    let foo: Foo637 = Foo637.Foo Foo636.foo
