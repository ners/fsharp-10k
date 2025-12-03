namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4272 = Foo of Foo4271 | Bar

[<RequireQualifiedAccess>]
module Foo4272 =
    let foo: Foo4272 = Foo4272.Foo Foo4271.foo
