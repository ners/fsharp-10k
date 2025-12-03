namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5733 = Foo of Foo5732 | Bar

[<RequireQualifiedAccess>]
module Foo5733 =
    let foo: Foo5733 = Foo5733.Foo Foo5732.foo
