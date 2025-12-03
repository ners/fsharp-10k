namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo233 = Foo of Foo232 | Bar

[<RequireQualifiedAccess>]
module Foo233 =
    let foo: Foo233 = Foo233.Foo Foo232.foo
