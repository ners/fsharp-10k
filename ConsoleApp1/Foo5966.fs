namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5966 = Foo of Foo5965 | Bar

[<RequireQualifiedAccess>]
module Foo5966 =
    let foo: Foo5966 = Foo5966.Foo Foo5965.foo
