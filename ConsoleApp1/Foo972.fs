namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo972 = Foo of Foo971 | Bar

[<RequireQualifiedAccess>]
module Foo972 =
    let foo: Foo972 = Foo972.Foo Foo971.foo
