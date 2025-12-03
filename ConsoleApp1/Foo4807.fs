namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4807 = Foo of Foo4806 | Bar

[<RequireQualifiedAccess>]
module Foo4807 =
    let foo: Foo4807 = Foo4807.Foo Foo4806.foo
