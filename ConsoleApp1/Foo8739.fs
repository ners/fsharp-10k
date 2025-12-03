namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8739 = Foo of Foo8738 | Bar

[<RequireQualifiedAccess>]
module Foo8739 =
    let foo: Foo8739 = Foo8739.Foo Foo8738.foo
