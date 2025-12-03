namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8407 = Foo of Foo8406 | Bar

[<RequireQualifiedAccess>]
module Foo8407 =
    let foo: Foo8407 = Foo8407.Foo Foo8406.foo
