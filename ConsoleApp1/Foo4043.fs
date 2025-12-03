namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4043 = Foo of Foo4042 | Bar

[<RequireQualifiedAccess>]
module Foo4043 =
    let foo: Foo4043 = Foo4043.Foo Foo4042.foo
