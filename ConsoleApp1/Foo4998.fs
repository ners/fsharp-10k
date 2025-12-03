namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4998 = Foo of Foo4997 | Bar

[<RequireQualifiedAccess>]
module Foo4998 =
    let foo: Foo4998 = Foo4998.Foo Foo4997.foo
