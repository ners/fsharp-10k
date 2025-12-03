namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4133 = Foo of Foo4132 | Bar

[<RequireQualifiedAccess>]
module Foo4133 =
    let foo: Foo4133 = Foo4133.Foo Foo4132.foo
