namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6333 = Foo of Foo6332 | Bar

[<RequireQualifiedAccess>]
module Foo6333 =
    let foo: Foo6333 = Foo6333.Foo Foo6332.foo
