namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3084 = Foo of Foo3083 | Bar

[<RequireQualifiedAccess>]
module Foo3084 =
    let foo: Foo3084 = Foo3084.Foo Foo3083.foo
