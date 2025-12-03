namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5676 = Foo of Foo5675 | Bar

[<RequireQualifiedAccess>]
module Foo5676 =
    let foo: Foo5676 = Foo5676.Foo Foo5675.foo
