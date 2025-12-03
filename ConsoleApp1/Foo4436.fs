namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4436 = Foo of Foo4435 | Bar

[<RequireQualifiedAccess>]
module Foo4436 =
    let foo: Foo4436 = Foo4436.Foo Foo4435.foo
