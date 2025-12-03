namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5579 = Foo of Foo5578 | Bar

[<RequireQualifiedAccess>]
module Foo5579 =
    let foo: Foo5579 = Foo5579.Foo Foo5578.foo
