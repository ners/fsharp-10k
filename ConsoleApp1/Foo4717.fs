namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4717 = Foo of Foo4716 | Bar

[<RequireQualifiedAccess>]
module Foo4717 =
    let foo: Foo4717 = Foo4717.Foo Foo4716.foo
