namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo269 = Foo of Foo268 | Bar

[<RequireQualifiedAccess>]
module Foo269 =
    let foo: Foo269 = Foo269.Foo Foo268.foo
