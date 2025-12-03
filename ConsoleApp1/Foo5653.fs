namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5653 = Foo of Foo5652 | Bar

[<RequireQualifiedAccess>]
module Foo5653 =
    let foo: Foo5653 = Foo5653.Foo Foo5652.foo
