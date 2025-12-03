namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5961 = Foo of Foo5960 | Bar

[<RequireQualifiedAccess>]
module Foo5961 =
    let foo: Foo5961 = Foo5961.Foo Foo5960.foo
