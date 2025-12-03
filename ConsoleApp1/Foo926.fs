namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo926 = Foo of Foo925 | Bar

[<RequireQualifiedAccess>]
module Foo926 =
    let foo: Foo926 = Foo926.Foo Foo925.foo
