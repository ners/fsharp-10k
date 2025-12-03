namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4568 = Foo of Foo4567 | Bar

[<RequireQualifiedAccess>]
module Foo4568 =
    let foo: Foo4568 = Foo4568.Foo Foo4567.foo
