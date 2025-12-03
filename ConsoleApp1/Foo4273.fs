namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4273 = Foo of Foo4272 | Bar

[<RequireQualifiedAccess>]
module Foo4273 =
    let foo: Foo4273 = Foo4273.Foo Foo4272.foo
