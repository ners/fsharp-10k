namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo665 = Foo of Foo664 | Bar

[<RequireQualifiedAccess>]
module Foo665 =
    let foo: Foo665 = Foo665.Foo Foo664.foo
