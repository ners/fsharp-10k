namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4629 = Foo of Foo4628 | Bar

[<RequireQualifiedAccess>]
module Foo4629 =
    let foo: Foo4629 = Foo4629.Foo Foo4628.foo
