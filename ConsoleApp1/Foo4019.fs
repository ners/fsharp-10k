namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4019 = Foo of Foo4018 | Bar

[<RequireQualifiedAccess>]
module Foo4019 =
    let foo: Foo4019 = Foo4019.Foo Foo4018.foo
