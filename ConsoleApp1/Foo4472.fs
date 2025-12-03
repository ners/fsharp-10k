namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4472 = Foo of Foo4471 | Bar

[<RequireQualifiedAccess>]
module Foo4472 =
    let foo: Foo4472 = Foo4472.Foo Foo4471.foo
