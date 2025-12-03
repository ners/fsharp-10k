namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5435 = Foo of Foo5434 | Bar

[<RequireQualifiedAccess>]
module Foo5435 =
    let foo: Foo5435 = Foo5435.Foo Foo5434.foo
