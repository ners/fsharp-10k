namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo31 = Foo of Foo30 | Bar

[<RequireQualifiedAccess>]
module Foo31 =
    let foo: Foo31 = Foo31.Foo Foo30.foo
