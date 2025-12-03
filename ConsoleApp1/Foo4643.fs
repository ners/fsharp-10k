namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4643 = Foo of Foo4642 | Bar

[<RequireQualifiedAccess>]
module Foo4643 =
    let foo: Foo4643 = Foo4643.Foo Foo4642.foo
