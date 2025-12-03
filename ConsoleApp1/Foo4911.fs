namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4911 = Foo of Foo4910 | Bar

[<RequireQualifiedAccess>]
module Foo4911 =
    let foo: Foo4911 = Foo4911.Foo Foo4910.foo
