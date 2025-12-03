namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo821 = Foo of Foo820 | Bar

[<RequireQualifiedAccess>]
module Foo821 =
    let foo: Foo821 = Foo821.Foo Foo820.foo
