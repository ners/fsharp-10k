namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo971 = Foo of Foo970 | Bar

[<RequireQualifiedAccess>]
module Foo971 =
    let foo: Foo971 = Foo971.Foo Foo970.foo
