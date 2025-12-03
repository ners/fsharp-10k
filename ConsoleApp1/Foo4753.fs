namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4753 = Foo of Foo4752 | Bar

[<RequireQualifiedAccess>]
module Foo4753 =
    let foo: Foo4753 = Foo4753.Foo Foo4752.foo
