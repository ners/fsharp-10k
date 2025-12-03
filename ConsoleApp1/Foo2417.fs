namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2417 = Foo of Foo2416 | Bar

[<RequireQualifiedAccess>]
module Foo2417 =
    let foo: Foo2417 = Foo2417.Foo Foo2416.foo
