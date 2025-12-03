namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo70 = Foo of Foo69 | Bar

[<RequireQualifiedAccess>]
module Foo70 =
    let foo: Foo70 = Foo70.Foo Foo69.foo
