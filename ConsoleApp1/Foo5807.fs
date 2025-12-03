namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5807 = Foo of Foo5806 | Bar

[<RequireQualifiedAccess>]
module Foo5807 =
    let foo: Foo5807 = Foo5807.Foo Foo5806.foo
