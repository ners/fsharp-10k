namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4808 = Foo of Foo4807 | Bar

[<RequireQualifiedAccess>]
module Foo4808 =
    let foo: Foo4808 = Foo4808.Foo Foo4807.foo
