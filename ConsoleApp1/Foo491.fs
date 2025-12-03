namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo491 = Foo of Foo490 | Bar

[<RequireQualifiedAccess>]
module Foo491 =
    let foo: Foo491 = Foo491.Foo Foo490.foo
