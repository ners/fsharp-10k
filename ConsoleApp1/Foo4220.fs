namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4220 = Foo of Foo4219 | Bar

[<RequireQualifiedAccess>]
module Foo4220 =
    let foo: Foo4220 = Foo4220.Foo Foo4219.foo
