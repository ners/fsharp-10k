namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5962 = Foo of Foo5961 | Bar

[<RequireQualifiedAccess>]
module Foo5962 =
    let foo: Foo5962 = Foo5962.Foo Foo5961.foo
