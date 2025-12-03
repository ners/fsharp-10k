namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo631 = Foo of Foo630 | Bar

[<RequireQualifiedAccess>]
module Foo631 =
    let foo: Foo631 = Foo631.Foo Foo630.foo
