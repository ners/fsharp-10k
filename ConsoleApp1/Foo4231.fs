namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4231 = Foo of Foo4230 | Bar

[<RequireQualifiedAccess>]
module Foo4231 =
    let foo: Foo4231 = Foo4231.Foo Foo4230.foo
