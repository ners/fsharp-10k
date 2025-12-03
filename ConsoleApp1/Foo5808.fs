namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5808 = Foo of Foo5807 | Bar

[<RequireQualifiedAccess>]
module Foo5808 =
    let foo: Foo5808 = Foo5808.Foo Foo5807.foo
