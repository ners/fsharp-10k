namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4460 = Foo of Foo4459 | Bar

[<RequireQualifiedAccess>]
module Foo4460 =
    let foo: Foo4460 = Foo4460.Foo Foo4459.foo
