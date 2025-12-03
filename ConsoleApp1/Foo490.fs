namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo490 = Foo of Foo489 | Bar

[<RequireQualifiedAccess>]
module Foo490 =
    let foo: Foo490 = Foo490.Foo Foo489.foo
