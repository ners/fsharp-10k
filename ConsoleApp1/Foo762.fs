namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo762 = Foo of Foo761 | Bar

[<RequireQualifiedAccess>]
module Foo762 =
    let foo: Foo762 = Foo762.Foo Foo761.foo
