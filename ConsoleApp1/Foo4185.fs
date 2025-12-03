namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4185 = Foo of Foo4184 | Bar

[<RequireQualifiedAccess>]
module Foo4185 =
    let foo: Foo4185 = Foo4185.Foo Foo4184.foo
