namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo270 = Foo of Foo269 | Bar

[<RequireQualifiedAccess>]
module Foo270 =
    let foo: Foo270 = Foo270.Foo Foo269.foo
