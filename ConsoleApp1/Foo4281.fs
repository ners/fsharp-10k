namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4281 = Foo of Foo4280 | Bar

[<RequireQualifiedAccess>]
module Foo4281 =
    let foo: Foo4281 = Foo4281.Foo Foo4280.foo
