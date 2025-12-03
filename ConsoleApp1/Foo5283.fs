namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5283 = Foo of Foo5282 | Bar

[<RequireQualifiedAccess>]
module Foo5283 =
    let foo: Foo5283 = Foo5283.Foo Foo5282.foo
