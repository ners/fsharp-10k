namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo689 = Foo of Foo688 | Bar

[<RequireQualifiedAccess>]
module Foo689 =
    let foo: Foo689 = Foo689.Foo Foo688.foo
