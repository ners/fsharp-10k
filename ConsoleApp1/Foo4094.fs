namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4094 = Foo of Foo4093 | Bar

[<RequireQualifiedAccess>]
module Foo4094 =
    let foo: Foo4094 = Foo4094.Foo Foo4093.foo
