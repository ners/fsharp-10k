namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo567 = Foo of Foo566 | Bar

[<RequireQualifiedAccess>]
module Foo567 =
    let foo: Foo567 = Foo567.Foo Foo566.foo
