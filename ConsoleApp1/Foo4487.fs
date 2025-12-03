namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4487 = Foo of Foo4486 | Bar

[<RequireQualifiedAccess>]
module Foo4487 =
    let foo: Foo4487 = Foo4487.Foo Foo4486.foo
