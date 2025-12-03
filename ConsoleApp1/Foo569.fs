namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo569 = Foo of Foo568 | Bar

[<RequireQualifiedAccess>]
module Foo569 =
    let foo: Foo569 = Foo569.Foo Foo568.foo
