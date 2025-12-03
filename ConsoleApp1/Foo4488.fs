namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4488 = Foo of Foo4487 | Bar

[<RequireQualifiedAccess>]
module Foo4488 =
    let foo: Foo4488 = Foo4488.Foo Foo4487.foo
