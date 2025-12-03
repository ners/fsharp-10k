namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4418 = Foo of Foo4417 | Bar

[<RequireQualifiedAccess>]
module Foo4418 =
    let foo: Foo4418 = Foo4418.Foo Foo4417.foo
