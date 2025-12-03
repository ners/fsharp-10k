namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo268 = Foo of Foo267 | Bar

[<RequireQualifiedAccess>]
module Foo268 =
    let foo: Foo268 = Foo268.Foo Foo267.foo
