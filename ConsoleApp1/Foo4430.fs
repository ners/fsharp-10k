namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4430 = Foo of Foo4429 | Bar

[<RequireQualifiedAccess>]
module Foo4430 =
    let foo: Foo4430 = Foo4430.Foo Foo4429.foo
