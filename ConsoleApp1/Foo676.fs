namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo676 = Foo of Foo675 | Bar

[<RequireQualifiedAccess>]
module Foo676 =
    let foo: Foo676 = Foo676.Foo Foo675.foo
