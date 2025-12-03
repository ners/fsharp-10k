namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4046 = Foo of Foo4045 | Bar

[<RequireQualifiedAccess>]
module Foo4046 =
    let foo: Foo4046 = Foo4046.Foo Foo4045.foo
