namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8781 = Foo of Foo8780 | Bar

[<RequireQualifiedAccess>]
module Foo8781 =
    let foo: Foo8781 = Foo8781.Foo Foo8780.foo
