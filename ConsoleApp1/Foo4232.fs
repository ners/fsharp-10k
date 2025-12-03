namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4232 = Foo of Foo4231 | Bar

[<RequireQualifiedAccess>]
module Foo4232 =
    let foo: Foo4232 = Foo4232.Foo Foo4231.foo
