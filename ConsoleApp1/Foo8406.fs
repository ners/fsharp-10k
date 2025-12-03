namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8406 = Foo of Foo8405 | Bar

[<RequireQualifiedAccess>]
module Foo8406 =
    let foo: Foo8406 = Foo8406.Foo Foo8405.foo
