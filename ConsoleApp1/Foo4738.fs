namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4738 = Foo of Foo4737 | Bar

[<RequireQualifiedAccess>]
module Foo4738 =
    let foo: Foo4738 = Foo4738.Foo Foo4737.foo
