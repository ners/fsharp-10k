namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8816 = Foo of Foo8815 | Bar

[<RequireQualifiedAccess>]
module Foo8816 =
    let foo: Foo8816 = Foo8816.Foo Foo8815.foo
