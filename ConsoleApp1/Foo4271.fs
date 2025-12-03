namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4271 = Foo of Foo4270 | Bar

[<RequireQualifiedAccess>]
module Foo4271 =
    let foo: Foo4271 = Foo4271.Foo Foo4270.foo
