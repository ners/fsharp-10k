namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo588 = Foo of Foo587 | Bar

[<RequireQualifiedAccess>]
module Foo588 =
    let foo: Foo588 = Foo588.Foo Foo587.foo
