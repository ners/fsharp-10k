namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5806 = Foo of Foo5805 | Bar

[<RequireQualifiedAccess>]
module Foo5806 =
    let foo: Foo5806 = Foo5806.Foo Foo5805.foo
