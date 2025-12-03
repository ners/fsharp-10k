namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo110 = Foo of Foo109 | Bar

[<RequireQualifiedAccess>]
module Foo110 =
    let foo: Foo110 = Foo110.Foo Foo109.foo
