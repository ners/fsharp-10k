namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4775 = Foo of Foo4774 | Bar

[<RequireQualifiedAccess>]
module Foo4775 =
    let foo: Foo4775 = Foo4775.Foo Foo4774.foo
