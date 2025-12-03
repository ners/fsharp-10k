namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8713 = Foo of Foo8712 | Bar

[<RequireQualifiedAccess>]
module Foo8713 =
    let foo: Foo8713 = Foo8713.Foo Foo8712.foo
