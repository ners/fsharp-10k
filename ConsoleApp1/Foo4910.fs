namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4910 = Foo of Foo4909 | Bar

[<RequireQualifiedAccess>]
module Foo4910 =
    let foo: Foo4910 = Foo4910.Foo Foo4909.foo
