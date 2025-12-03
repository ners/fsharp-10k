namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo457 = Foo of Foo456 | Bar

[<RequireQualifiedAccess>]
module Foo457 =
    let foo: Foo457 = Foo457.Foo Foo456.foo
