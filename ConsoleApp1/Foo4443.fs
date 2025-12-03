namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4443 = Foo of Foo4442 | Bar

[<RequireQualifiedAccess>]
module Foo4443 =
    let foo: Foo4443 = Foo4443.Foo Foo4442.foo
