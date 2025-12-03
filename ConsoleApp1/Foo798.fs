namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo798 = Foo of Foo797 | Bar

[<RequireQualifiedAccess>]
module Foo798 =
    let foo: Foo798 = Foo798.Foo Foo797.foo
