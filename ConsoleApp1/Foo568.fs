namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo568 = Foo of Foo567 | Bar

[<RequireQualifiedAccess>]
module Foo568 =
    let foo: Foo568 = Foo568.Foo Foo567.foo
