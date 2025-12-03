namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4676 = Foo of Foo4675 | Bar

[<RequireQualifiedAccess>]
module Foo4676 =
    let foo: Foo4676 = Foo4676.Foo Foo4675.foo
