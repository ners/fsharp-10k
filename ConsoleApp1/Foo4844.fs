namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4844 = Foo of Foo4843 | Bar

[<RequireQualifiedAccess>]
module Foo4844 =
    let foo: Foo4844 = Foo4844.Foo Foo4843.foo
