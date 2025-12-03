namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4757 = Foo of Foo4756 | Bar

[<RequireQualifiedAccess>]
module Foo4757 =
    let foo: Foo4757 = Foo4757.Foo Foo4756.foo
