namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4959 = Foo of Foo4958 | Bar

[<RequireQualifiedAccess>]
module Foo4959 =
    let foo: Foo4959 = Foo4959.Foo Foo4958.foo
