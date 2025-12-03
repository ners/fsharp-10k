namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo473 = Foo of Foo472 | Bar

[<RequireQualifiedAccess>]
module Foo473 =
    let foo: Foo473 = Foo473.Foo Foo472.foo
