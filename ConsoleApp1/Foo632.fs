namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo632 = Foo of Foo631 | Bar

[<RequireQualifiedAccess>]
module Foo632 =
    let foo: Foo632 = Foo632.Foo Foo631.foo
