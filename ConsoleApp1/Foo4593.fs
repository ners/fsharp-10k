namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4593 = Foo of Foo4592 | Bar

[<RequireQualifiedAccess>]
module Foo4593 =
    let foo: Foo4593 = Foo4593.Foo Foo4592.foo
