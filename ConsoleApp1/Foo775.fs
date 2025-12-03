namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo775 = Foo of Foo774 | Bar

[<RequireQualifiedAccess>]
module Foo775 =
    let foo: Foo775 = Foo775.Foo Foo774.foo
