namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo13 = Foo of Foo12 | Bar

[<RequireQualifiedAccess>]
module Foo13 =
    let foo: Foo13 = Foo13.Foo Foo12.foo
