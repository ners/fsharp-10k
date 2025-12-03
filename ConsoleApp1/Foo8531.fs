namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8531 = Foo of Foo8530 | Bar

[<RequireQualifiedAccess>]
module Foo8531 =
    let foo: Foo8531 = Foo8531.Foo Foo8530.foo
