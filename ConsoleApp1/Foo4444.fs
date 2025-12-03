namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4444 = Foo of Foo4443 | Bar

[<RequireQualifiedAccess>]
module Foo4444 =
    let foo: Foo4444 = Foo4444.Foo Foo4443.foo
