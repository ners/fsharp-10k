namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8676 = Foo of Foo8675 | Bar

[<RequireQualifiedAccess>]
module Foo8676 =
    let foo: Foo8676 = Foo8676.Foo Foo8675.foo
