namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5601 = Foo of Foo5600 | Bar

[<RequireQualifiedAccess>]
module Foo5601 =
    let foo: Foo5601 = Foo5601.Foo Foo5600.foo
