namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5769 = Foo of Foo5768 | Bar

[<RequireQualifiedAccess>]
module Foo5769 =
    let foo: Foo5769 = Foo5769.Foo Foo5768.foo
