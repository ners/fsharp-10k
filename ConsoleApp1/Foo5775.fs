namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5775 = Foo of Foo5774 | Bar

[<RequireQualifiedAccess>]
module Foo5775 =
    let foo: Foo5775 = Foo5775.Foo Foo5774.foo
