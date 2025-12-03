namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4774 = Foo of Foo4773 | Bar

[<RequireQualifiedAccess>]
module Foo4774 =
    let foo: Foo4774 = Foo4774.Foo Foo4773.foo
