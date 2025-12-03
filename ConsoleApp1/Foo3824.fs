namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3824 = Foo of Foo3823 | Bar

[<RequireQualifiedAccess>]
module Foo3824 =
    let foo: Foo3824 = Foo3824.Foo Foo3823.foo
