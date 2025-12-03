namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo763 = Foo of Foo762 | Bar

[<RequireQualifiedAccess>]
module Foo763 =
    let foo: Foo763 = Foo763.Foo Foo762.foo
