namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4752 = Foo of Foo4751 | Bar

[<RequireQualifiedAccess>]
module Foo4752 =
    let foo: Foo4752 = Foo4752.Foo Foo4751.foo
