namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo119 = Foo of Foo118 | Bar

[<RequireQualifiedAccess>]
module Foo119 =
    let foo: Foo119 = Foo119.Foo Foo118.foo
