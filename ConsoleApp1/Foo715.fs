namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo715 = Foo of Foo714 | Bar

[<RequireQualifiedAccess>]
module Foo715 =
    let foo: Foo715 = Foo715.Foo Foo714.foo
