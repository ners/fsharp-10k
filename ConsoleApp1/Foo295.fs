namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo295 = Foo of Foo294 | Bar

[<RequireQualifiedAccess>]
module Foo295 =
    let foo: Foo295 = Foo295.Foo Foo294.foo
