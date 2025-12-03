namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5882 = Foo of Foo5881 | Bar

[<RequireQualifiedAccess>]
module Foo5882 =
    let foo: Foo5882 = Foo5882.Foo Foo5881.foo
