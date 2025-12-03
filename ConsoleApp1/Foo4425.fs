namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4425 = Foo of Foo4424 | Bar

[<RequireQualifiedAccess>]
module Foo4425 =
    let foo: Foo4425 = Foo4425.Foo Foo4424.foo
